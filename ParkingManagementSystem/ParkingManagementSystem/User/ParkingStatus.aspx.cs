using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ParkingManagementSystem.User
{
    public partial class ParkingStatus : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindParkingSpaces();
            }
        }

        /// <summary>
        /// 从数据库获取车位数据并绑定到Repeater控件
        /// </summary>
        private void BindParkingSpaces()
        {
            try
            {
                // 查询所有车位信息，按区域和编号排序
                string sql = "SELECT SpaceID, SpaceNumber, IsOccupied, LocationArea FROM ParkingSpaces ORDER BY LocationArea, SpaceNumber";

                // 执行查询
                DataTable dt = DBHelper.ExecuteQuery(sql);

                // 将数据源绑定到Repeater
                rptParkingSpaces.DataSource = dt;
                rptParkingSpaces.DataBind();
            }
            catch (Exception ex)
            {
                // 如果发生错误，则显示错误信息
                lblError.Text = "无法加载车位信息，请联系管理员。错误：" + ex.Message;
                lblError.Visible = true;
            }
        }
        public static class DBHelper
        {
            // 从Web.config获取数据库连接字符串
            private static readonly string connectionString = ConfigurationManager.ConnectionStrings["ParkingDB"].ConnectionString;

            /// <summary>
            /// 执行查询，返回DataTable
            /// </summary>
            /// <param name="sql">SQL查询语句</param>
            /// <param name="parameters">SQL参数数组</param>
            /// <returns>查询结果集</returns>
            public static DataTable ExecuteQuery(string sql, SqlParameter[] parameters = null)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        return dataTable;
                    }
                }
            }

            /// <summary>
            /// 执行非查询SQL语句（INSERT, UPDATE, DELETE等）
            /// </summary>
            /// <param name="sql">SQL语句</param>
            /// <param name="parameters">SQL参数数组</param>
            /// <returns>受影响的行数</returns>
            public static int ExecuteNonQuery(string sql, SqlParameter[] parameters = null)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                }
            }

            /// <summary>
            /// 执行查询，返回第一行第一列的值
            /// </summary>
            /// <param name="sql">SQL查询语句</param>
            /// <param name="parameters">SQL参数数组</param>
            /// <returns>查询结果的第一行第一列的值</returns>
            public static object ExecuteScalar(string sql, SqlParameter[] parameters = null)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        if (parameters != null)
                        {
                            command.Parameters.AddRange(parameters);
                        }

                        connection.Open();
                        return command.ExecuteScalar();
                    }
                }
            }

            /// <summary>
            /// 获取数据库连接
            /// </summary>
            /// <returns>SqlConnection对象</returns>
            public static SqlConnection GetConnection()
            {
                return new SqlConnection(connectionString);
            }
        }
    }
}