using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

namespace ParkingManagementSystem.User
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        private void LoadUserProfile()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);
                string sql = "SELECT Username, FullName, LicensePlate FROM Users WHERE UserID = @UserID";
                DataTable dt = DBHelper.ExecuteQuery(sql, new SqlParameter("@UserID", userId));

                if (dt.Rows.Count > 0)
                {
                    lblUsername.Text = dt.Rows[0]["Username"].ToString();
                    lblFullName.Text = dt.Rows[0]["FullName"].ToString();
                    txtLicensePlate.Text = dt.Rows[0]["LicensePlate"].ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("加载用户信息失败: " + ex.Message, Color.Red);
            }
        }

        protected void btnUpdateInfo_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);
                string newLicensePlate = txtLicensePlate.Text.Trim();

                if (string.IsNullOrEmpty(newLicensePlate))
                {
                    ShowMessage("车牌号不能为空！", Color.Red);
                    return;
                }

                string sql = "UPDATE Users SET LicensePlate = @LicensePlate WHERE UserID = @UserID";
                SqlParameter[] parameters = {
                    new SqlParameter("@LicensePlate", newLicensePlate),
                    new SqlParameter("@UserID", userId)
                };

                int rowsAffected = DBHelper.ExecuteNonQuery(sql, parameters);
                if (rowsAffected > 0)
                {
                    ShowMessage("车牌号更新成功！", Color.Green);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // 唯一键冲突
                {
                    ShowMessage("更新失败：该车牌号已被其他用户注册。", Color.Red);
                }
                else
                {
                    ShowMessage("数据库错误：" + ex.Message, Color.Red);
                }
            }
            catch (Exception ex)
            {
                ShowMessage("发生未知错误：" + ex.Message, Color.Red);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            string oldPassword = txtOldPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmNewPassword.Text;

            // 基本验证
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword) || string.IsNullOrEmpty(confirmPassword))
            {
                ShowMessage("所有密码字段都不能为空！", Color.Red);
                return;
            }

            if (newPassword != confirmPassword)
            {
                // CompareValidator应该已经处理，但最好有服务器端双重检查
                ShowMessage("两次输入的新密码不一致！", Color.Red);
                return;
            }

            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);

                // 1. 验证旧密码是否正确
                string sqlSelect = "SELECT Password FROM Users WHERE UserID = @UserID";
                DataTable dt = DBHelper.ExecuteQuery(sqlSelect, new SqlParameter("@UserID", userId));

                if (dt.Rows.Count > 0)
                {
                    string currentPassword = dt.Rows[0]["Password"].ToString();
                    if (currentPassword != oldPassword)
                    {
                        ShowMessage("旧密码不正确！", Color.Red);
                        return;
                    }

                    // 2. 旧密码正确，更新为新密码
                    string sqlUpdate = "UPDATE Users SET Password = @NewPassword WHERE UserID = @UserID";
                    SqlParameter[] parameters = {
                        new SqlParameter("@NewPassword", newPassword),
                        new SqlParameter("@UserID", userId)
                    };

                    DBHelper.ExecuteNonQuery(sqlUpdate, parameters);
                    ShowMessage("密码修改成功！", Color.Green);

                    // 清空密码框
                    txtOldPassword.Text = "";
                    txtNewPassword.Text = "";
                    txtConfirmNewPassword.Text = "";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("修改密码时发生错误：" + ex.Message, Color.Red);
            }
        }

        // 一个辅助方法，用于显示消息
        private void ShowMessage(string message, Color color)
        {
            lblMessage.Text = message;
            lblMessage.ForeColor = color;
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