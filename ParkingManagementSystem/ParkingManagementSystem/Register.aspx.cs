using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing; // 用于设置颜色的命名空间

namespace ParkingManagementSystem
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 此页面不需要在加载时执行特殊逻辑
        }

        /// <summary>
        /// "立即注册"按钮的点击事件
        /// </summary>
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // 首先，触发服务器端验证并检查结果
            if (!Page.IsValid)
            {
                return; // 如果验证失败，则停止执行后续代码
            }

            // 从文本框获取用户输入
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string licensePlate = txtLicensePlate.Text.Trim();
            string role = "User"; // 新注册用户默认为普通用户

            // 构建插入数据库的SQL语句
            string sql = "INSERT INTO Users (Username, Password, FullName, LicensePlate, Role) VALUES (@Username, @Password, @FullName, @LicensePlate, @Role)";

            // 使用参数化查询防止SQL注入
            SqlParameter[] parameters = {
                new SqlParameter("@Username", username),
                new SqlParameter("@Password", password),
                new SqlParameter("@FullName", fullName),
                new SqlParameter("@LicensePlate", licensePlate),
                new SqlParameter("@Role", role)
            };

            try
            {
                // 调用DBHelper执行插入操作
                int rowsAffected = DBHelper.ExecuteNonQuery(sql, parameters);
                if (rowsAffected > 0)
                {
                    // 注册成功
                    ShowSuccessMessage("注册成功！现在您可以返回登录了。");
                    btnRegister.Enabled = false; // 防止重复提交
                }
                else
                {
                    ShowErrorMessage("注册失败，未知错误。");
                }
            }
            catch (SqlException ex)
            {
                // 捕获数据库异常，主要是处理唯一键冲突
                if (ex.Number == 2627) // 唯一约束冲突的错误代码
                {
                    ShowErrorMessage("注册失败：用户名或车牌号已被占用！");
                }
                else
                {
                    // 其他数据库错误
                    ShowErrorMessage("注册失败，发生数据库错误。");
                }
            }
            catch (Exception ex)
            {
                // 捕获其他所有未知异常
                ShowErrorMessage($"注册失败，发生系统错误: {ex.Message}");
            }
        }

        // 显示错误消息
        private void ShowErrorMessage(string message)
        {
            lblMessage.CssClass = "error-message";
            lblMessage.Text = message;
            lblMessage.Visible = true;
        }

        // 显示成功消息
        private void ShowSuccessMessage(string message)
        {
            lblMessage.CssClass = "success-message";
            lblMessage.Text = message;
            lblMessage.Visible = true;
        }

        public static class DBHelper
        {
            // 从 Web.config 文件中读取名为 "ParkingDB" 的数据库连接字符串。
            // readonly 确保此连接字符串在程序运行时不会被修改。
            private static readonly string connectionString = ConfigurationManager.ConnectionStrings["ParkingDB"].ConnectionString;

            /// <summary>
            /// 执行一个SQL查询语句，并返回一个包含查询结果的 DataTable。
            /// 此方法主要用于 SELECT 操作。
            /// </summary>
            /// <param name="sql">要执行的T-SQL语句。</param>
            /// <param name="parameters">一个可选的SQL参数数组，用于防止SQL注入。</param>
            /// <returns>一个包含查询结果的 DataTable。</returns>
            public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
            {
                // 使用 'using' 语句可以确保数据库连接等资源在使用后被正确关闭和释放，即使发生异常。
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // 如果传入了参数，则将它们添加到SqlCommand的Parameters集合中。
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        // SqlDataAdapter 充当数据库和DataSet之间的桥梁。
                        using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            // Fill方法会打开连接，执行查询，并将结果填充到DataTable中，然后关闭连接。
                            sda.Fill(dt);
                            return dt;
                        }
                    }
                }
            }

            /// <summary>
            /// 执行一个SQL语句，该语句不返回结果集（如 INSERT, UPDATE, DELETE）。
            /// </summary>
            /// <param name="sql">要执行的T-SQL语句。</param>
            /// <param name="parameters">一个可选的SQL参数数组，用于防止SQL注入。</param>
            /// <returns>一个整数，表示受SQL语句影响的行数。</returns>
            public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        // 对于非查询操作，需要手动打开和关闭连接。
                        conn.Open();
                        // ExecuteNonQuery 执行命令并返回受影响的行数。
                        return cmd.ExecuteNonQuery();
                    }
                }
            }

            /// <summary>
            /// 执行一个查询，并返回查询结果集中的第一行的第一列。忽略其他列或行。
            /// 此方法常用于执行返回单个值的聚合函数（如 COUNT(*), SUM(Price) 等）。
            /// </summary>
            /// <param name="sql">要执行的T-SQL语句。</param>
            /// <param name="parameters">一个可选的SQL参数数组。</param>
            /// <returns>一个对象，表示查询结果的第一行第一列。如果结果集为空，则返回 null。</returns>
            public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (parameters != null && parameters.Length > 0)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        conn.Open();
                        // ExecuteScalar 执行查询并返回结果集的第一行第一列。
                        return cmd.ExecuteScalar();
                    }
                }
            }
        }
    }
}
