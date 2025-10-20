using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem.Admin
{
    public partial class RecordManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["SortExpression"] = "EntryTime";
                ViewState["SortDirection"] = "DESC";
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

                string searchTerm = txtSearchTerm.Text.Trim();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    conditions.Add("(u.Username LIKE @SearchTerm OR u.FullName LIKE @SearchTerm OR u.LicensePlate LIKE @SearchTerm)");
                    parameters.Add(new SqlParameter("@SearchTerm", $"%{searchTerm}%"));
                }

                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    conditions.Add("pr.EntryTime >= @StartDate");
                    parameters.Add(new SqlParameter("@StartDate", Convert.ToDateTime(txtStartDate.Text)));
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    conditions.Add("pr.EntryTime < @EndDate");
                    parameters.Add(new SqlParameter("@EndDate", Convert.ToDateTime(txtEndDate.Text).AddDays(1)));
                }

                if (conditions.Count > 0)
                    sbSql.Append(" WHERE " + string.Join(" AND ", conditions));

                string sortExp = ViewState["SortExpression"] as string ?? "EntryTime";
                string sortDir = ViewState["SortDirection"] as string ?? "DESC";
                sbSql.Append($" ORDER BY {sortExp} {sortDir}");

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

        protected void gvRecords_Sorting(object sender, GridViewSortEventArgs e)
        {
            string sortExpression = e.SortExpression;
            string lastSortExpression = ViewState["SortExpression"] as string ?? "";
            string sortDirection = ViewState["SortDirection"] as string ?? "ASC";

            sortDirection = (lastSortExpression == sortExpression)
                            ? (sortDirection == "ASC" ? "DESC" : "ASC")
                            : "ASC";

            ViewState["SortExpression"] = sortExpression;
            ViewState["SortDirection"] = sortDirection;

            BindRecordsGrid();
        }

        protected void gvRecords_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                string sortExpression = ViewState["SortExpression"] as string;
                string sortDirection = ViewState["SortDirection"] as string;

                for (int i = 0; i < gvRecords.Columns.Count; i++)
                {
                    DataControlField col = gvRecords.Columns[i];
                    if (!string.IsNullOrEmpty(col.SortExpression))
                    {
                        TableCell cell = e.Row.Cells[i];

                        if (cell.Controls.Count > 0 && cell.Controls[0] is LinkButton lb)
                        {
                            string arrow = "";
                            if (col.SortExpression == sortExpression)
                                arrow = sortDirection == "ASC" ? " ↑" : " ↓";

                            lb.Text = col.HeaderText + arrow; // 只修改 LinkButton 文本
                        }
                    }
                }
            }

            // DataRow 显示出场时间和费用
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                DataRowView rowView = (DataRowView)e.Row.DataItem;

                Label lblExitTime = (Label)e.Row.FindControl("lblExitTime");
                Label lblFee = (Label)e.Row.FindControl("lblFee");

                if (rowView["ExitTime"] == DBNull.Value)
                {
                    lblExitTime.Text = "停车中";
                    lblFee.Text = "-";
                }
                else
                {
                    lblExitTime.Text = Convert.ToDateTime(rowView["ExitTime"]).ToString("yyyy-MM-dd HH:mm");
                    lblFee.Text = string.Format("{0:F2}", rowView["Fee"]);
                }
            }
        }

        protected void gvRecords_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvRecords.PageIndex = e.NewPageIndex;
            BindRecordsGrid();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvRecords.PageIndex = 0;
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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txtSearchTerm.Text.Trim();
                string sortExp = ViewState["SortExpression"] as string ?? "EntryTime";
                string sortDir = ViewState["SortDirection"] as string ?? "DESC";
                string datetime = DateTime.Now.ToString("yyyyMMddhhmmss");

                DataTable dt = GetRecordsData(searchTerm, sortExp, sortDir);
                if (dt.Rows.Count == 0)
                {
                    lblMessage.Text = "没有数据可导出。";
                    return;
                }

                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=ParkingRecords"+ datetime + ".xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.ms-excel";

                using (System.IO.StringWriter sw = new System.IO.StringWriter())
                {
                    using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                    {
                        GridView exportGV = new GridView();
                        exportGV.DataSource = dt;
                        exportGV.DataBind();
                        exportGV.RenderControl(hw);
                        Response.Output.Write(sw.ToString());
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "导出 Excel 出错：" + ex.Message;
            }
        }

        // 辅助方法获取数据
        private DataTable GetRecordsData(string searchTerm, string sortExpression, string sortDirection)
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

            if (!string.IsNullOrEmpty(searchTerm))
            {
                conditions.Add("(u.Username LIKE @SearchTerm OR u.FullName LIKE @SearchTerm OR u.LicensePlate LIKE @SearchTerm)");
                parameters.Add(new SqlParameter("@SearchTerm", $"%{searchTerm}%"));
            }

            if (!string.IsNullOrEmpty(txtStartDate.Text))
            {
                conditions.Add("pr.EntryTime >= @StartDate");
                parameters.Add(new SqlParameter("@StartDate", Convert.ToDateTime(txtStartDate.Text)));
            }

            if (!string.IsNullOrEmpty(txtEndDate.Text))
            {
                conditions.Add("pr.EntryTime < @EndDate");
                parameters.Add(new SqlParameter("@EndDate", Convert.ToDateTime(txtEndDate.Text).AddDays(1)));
            }

            if (conditions.Count > 0)
                sbSql.Append(" WHERE " + string.Join(" AND ", conditions));

            sbSql.Append($" ORDER BY {sortExpression} {sortDirection}");

            return DBHelper.ExecuteQuery(sbSql.ToString(), parameters.ToArray());
        }

        // 覆盖 VerifyRenderingInServerForm 以支持导出
        public override void VerifyRenderingInServerForm(Control control)
        {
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