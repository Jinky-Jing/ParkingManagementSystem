using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem.User
{
    public partial class MyRecords : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindRecordsGrid();
            }
        }

        private void BindRecordsGrid()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserID"]);
                string sql = @"SELECT 
                                 ps.SpaceNumber, 
                                 ps.LocationArea, 
                                 pr.EntryTime, 
                                 pr.ExitTime, 
                                 pr.Fee 
                               FROM ParkingRecords pr
                               JOIN ParkingSpaces ps ON pr.SpaceID = ps.SpaceID
                               WHERE pr.UserID = @UserID
                               ORDER BY pr.EntryTime DESC"; // 按入场时间降序排序

                DataTable dt = DBHelper.ExecuteQuery(sql, new System.Data.SqlClient.SqlParameter("@UserID", userId));

                gvMyRecords.DataSource = dt;
                gvMyRecords.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "加载记录失败：" + ex.Message;
            }
        }

        // 处理GridView翻页
        protected void gvMyRecords_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvMyRecords.PageIndex = e.NewPageIndex;
            BindRecordsGrid();
        }

        // 在每一行数据绑定到GridView时触发此事件，用于处理自定义列的显示逻辑
        protected void gvMyRecords_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // 获取当前行绑定的数据项
                DataRowView rowView = (DataRowView)e.Row.DataItem;

                // 查找TemplateField中的控件
                Label lblExitTime = (Label)e.Row.FindControl("lblExitTime");
                Label lblFee = (Label)e.Row.FindControl("lblFee");
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                // 检查ExitTime是否为空
                if (rowView["ExitTime"] == DBNull.Value)
                {
                    // 车辆仍在场内
                    lblExitTime.Text = "-";
                    lblFee.Text = "-";
                    lblStatus.Text = "停车中";
                    lblStatus.CssClass = "status-parked";
                }
                else
                {
                    // 车辆已离场
                    lblExitTime.Text = Convert.ToDateTime(rowView["ExitTime"]).ToString("yyyy-MM-dd HH:mm");
                    lblFee.Text = string.Format("{0:F2}", rowView["Fee"]); // 格式化为两位小数
                    lblStatus.Text = "已完成";
                    lblStatus.CssClass = "status-finished";
                }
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