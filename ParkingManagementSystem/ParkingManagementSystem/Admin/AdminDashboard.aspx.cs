using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ParkingManagementSystem.Admin
{
    public partial class AdminDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // 从Session获取并显示管理员名字
                if (Session["FullName"] != null)
                {
                    ltlAdminName.Text = Session["FullName"].ToString();
                }

                LoadDashboardStats();
            }
        }

        private void LoadDashboardStats()
        {
            try
            {
                // 使用一条SQL语句查询多个统计数据，提高效率
                string sql = @"
                    SELECT 
                        (SELECT COUNT(*) FROM ParkingSpaces) AS TotalSpaces,
                        (SELECT COUNT(*) FROM ParkingSpaces WHERE IsOccupied = 1) AS OccupiedSpaces,
                        (SELECT COUNT(*) FROM Users) AS TotalUsers;";

                DataTable dt = DBHelper.ExecuteQuery(sql);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    int totalSpaces = Convert.ToInt32(row["TotalSpaces"]);
                    int occupiedSpaces = Convert.ToInt32(row["OccupiedSpaces"]);
                    int totalUsers = Convert.ToInt32(row["TotalUsers"]);
                    int availableSpaces = totalSpaces - occupiedSpaces;

                    double occupancyRate = 0;
                    if (totalSpaces > 0)
                    {
                        occupancyRate = (double)occupiedSpaces / totalSpaces * 100;
                    }

                    // 更新前端Literal控件的文本
                    ltlTotalSpaces.Text = totalSpaces.ToString();
                    ltlOccupiedSpaces.Text = occupiedSpaces.ToString();
                    ltlAvailableSpaces.Text = availableSpaces.ToString();
                    ltlOccupancyRate.Text = $"{occupancyRate:F1}%"; // 格式化为一位小数的百分比
                    ltlTotalUsers.Text = totalUsers.ToString();
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "加载统计数据时出错：" + ex.Message;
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