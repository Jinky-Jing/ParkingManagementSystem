using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ParkingManagementSystem.User
{
    public partial class UserDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 母版页已经检查过登录状态，这里无需重复检查
            if (!IsPostBack)
            {
                LoadDashboard();
            }
        }

        /// <summary>
        /// 加载仪表盘数据
        /// </summary>
        private void LoadDashboard()
        {
            try
            {
                // 1. 设置欢迎信息
                ltlWelcomeMessage.Text = $"欢迎您，{Session["FullName"]}！";

                // 2. 查询当前用户的停车状态
                int userId = Convert.ToInt32(Session["UserID"]);
                string sql = @"SELECT 
                                 pr.EntryTime, 
                                 ps.SpaceNumber 
                               FROM ParkingRecords pr
                               JOIN ParkingSpaces ps ON pr.SpaceID = ps.SpaceID
                               WHERE pr.UserID = @UserID AND pr.ExitTime IS NULL"; // ExitTime为空表示车辆在场

                SqlParameter[] parameters = { new SqlParameter("@UserID", userId) };

                DataTable dt = DBHelper.ExecuteQuery(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    // 用户有车在场
                    pnlIsParked.Visible = true;
                    pnlNotParked.Visible = false;

                    DateTime entryTime = Convert.ToDateTime(dt.Rows[0]["EntryTime"]);
                    string spaceNumber = dt.Rows[0]["SpaceNumber"].ToString();

                    // 显示信息
                    lblSpaceNumber.Text = spaceNumber;
                    lblEntryTime.Text = entryTime.ToString("yyyy-MM-dd HH:mm:ss");

                    // 计算已停时长
                    TimeSpan duration = DateTime.Now - entryTime;
                    lblDuration.Text = $"{(int)duration.TotalDays} 天 {duration.Hours} 小时 {duration.Minutes} 分钟";
                }
                else
                {
                    // 用户无车在场
                    pnlIsParked.Visible = false;
                    pnlNotParked.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "加载数据时出错，请稍后重试。错误详情：" + ex.Message;
            }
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