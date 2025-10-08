using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem.Admin
{
    public partial class RecordManagement : System.Web.UI.Page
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
                var sbSql = new StringBuilder(@"
                    SELECT pr.RecordID, u.Username, u.FullName, u.LicensePlate, 
                           ps.SpaceNumber, pr.EntryTime, pr.ExitTime, pr.Fee 
                    FROM ParkingRecords pr
                    JOIN Users u ON pr.UserID = u.UserID
                    JOIN ParkingSpaces ps ON pr.SpaceID = ps.SpaceID
                ");

                var conditions = new List<string>();
                var parameters = new List<SqlParameter>();

                // 处理关键词搜索
                string searchTerm = txtSearchTerm.Text.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    conditions.Add("(u.Username LIKE @SearchTerm OR u.FullName LIKE @SearchTerm OR u.LicensePlate LIKE @SearchTerm)");
                    parameters.Add(new SqlParameter("@SearchTerm", $"%{searchTerm}%"));
                }

                // 处理开始日期
                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    conditions.Add("pr.EntryTime >= @StartDate");
                    parameters.Add(new SqlParameter("@StartDate", Convert.ToDateTime(txtStartDate.Text)));
                }

                // 处理结束日期 (加一天以包含当天所有记录)
                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    conditions.Add("pr.EntryTime < @EndDate");
                    parameters.Add(new SqlParameter("@EndDate", Convert.ToDateTime(txtEndDate.Text).AddDays(1)));
                }

                if (conditions.Count > 0)
                {
                    sbSql.Append(" WHERE " + string.Join(" AND ", conditions));
                }

                sbSql.Append(" ORDER BY pr.EntryTime DESC");

                DataTable dt = DBHelper.ExecuteQuery(sbSql.ToString(), parameters.ToArray());
                gvRecords.DataSource = dt;
                gvRecords.DataBind();
            }
            catch (FormatException)
            {
                lblMessage.Text = "日期格式不正确，请重新输入。";
            }
            catch (Exception ex)
            {
                lblMessage.Text = "查询记录失败：" + ex.Message;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvRecords.PageIndex = 0; // 新的搜索从第一页开始
            BindRecordsGrid();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchTerm.Text = "";
            txtStartDate.Text = "";
            txtEndDate.Text = "";
            gvRecords.PageIndex = 0;
            lblMessage.Text = "";
            BindRecordsGrid();
        }

        protected void gvRecords_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvRecords.PageIndex = e.NewPageIndex;
            BindRecordsGrid();
        }

        protected void gvRecords_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView rowView = (DataRowView)e.Row.DataItem;

                Label lblExitTime = (Label)e.Row.FindControl("lblExitTime");
                Label lblFee = (Label)e.Row.FindControl("lblFee");

                if (rowView["ExitTime"] == DBNull.Value)
                {
                    lblExitTime.Text = "<strong>停车中</strong>";
                    lblFee.Text = "-";
                }
                else
                {
                    lblExitTime.Text = Convert.ToDateTime(rowView["ExitTime"]).ToString("yyyy-MM-dd HH:mm");
                    lblFee.Text = string.Format("{0:F2}", rowView["Fee"]);
                }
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