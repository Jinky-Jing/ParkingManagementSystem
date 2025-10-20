using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem.Admin
{
    public partial class UserManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ViewState["SortExpression"] = "UserID";
                ViewState["SortDirection"] = "ASC";
                BindUserGrid();
            }
        }

        private void BindUserGrid(string searchTerm = "", string sortExpression = null, string sortDirection = "ASC")
        {
            try
            {
                string sql = "SELECT UserID, Username, FullName, LicensePlate, RegistrationDate, Role FROM Users";
                SqlParameter[] parameters;

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    sql += " WHERE Username LIKE @SearchTerm OR FullName LIKE @SearchTerm OR LicensePlate LIKE @SearchTerm";
                    parameters = new[] { new SqlParameter("@SearchTerm", $"%{searchTerm}%") };
                }
                else
                {
                    parameters = new SqlParameter[0];
                }

                sql += !string.IsNullOrEmpty(sortExpression)
                       ? $" ORDER BY {sortExpression} {sortDirection}"
                       : " ORDER BY UserID ASC";

                DataTable dt = DBHelper.ExecuteQuery(sql, parameters);
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("加载用户列表失败: " + ex.Message, Color.Red);
            }
        }

        protected void gvUsers_Sorting(object sender, GridViewSortEventArgs e)
        {
            string sortExpression = e.SortExpression;
            string sortDirection = ViewState["SortDirection"] as string ?? "ASC";
            string lastSortExpression = ViewState["SortExpression"] as string ?? "";

            sortDirection = (lastSortExpression == sortExpression)
                            ? (sortDirection == "ASC" ? "DESC" : "ASC")
                            : "ASC";

            ViewState["SortDirection"] = sortDirection;
            ViewState["SortExpression"] = sortExpression;

            BindUserGrid(txtSearchUser.Text.Trim(), sortExpression, sortDirection);
        }

        protected void gvUsers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                string sortExpression = ViewState["SortExpression"] as string;
                string sortDirection = ViewState["SortDirection"] as string;

                for (int i = 0; i < gvUsers.Columns.Count; i++)
                {
                    DataControlField col = gvUsers.Columns[i];
                    if (!string.IsNullOrEmpty(col.SortExpression))
                    {
                        TableCell cell = e.Row.Cells[i];

                        if (cell.Controls.Count > 0 && cell.Controls[0] is LinkButton lb)
                        {
                            string arrow = "";
                            if (col.SortExpression == sortExpression)
                                arrow = sortDirection == "ASC" ? " ↑" : " ↓";

                            lb.Text = col.HeaderText + arrow; // 只修改 LinkButton 的文本，保留排序事件
                        }
                    }
                }
            }
        }

        protected void gvUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUsers.PageIndex = e.NewPageIndex;
            BindUserGrid(txtSearchUser.Text.Trim(),
                         ViewState["SortExpression"] as string,
                         ViewState["SortDirection"] as string);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvUsers.PageIndex = 0;
            BindUserGrid(txtSearchUser.Text.Trim(),
                         ViewState["SortExpression"] as string,
                         ViewState["SortDirection"] as string);
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchUser.Text = "";
            gvUsers.PageIndex = 0;
            BindUserGrid();
        }

        protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int userIdToDelete = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);

                string deleteRecordsSql = "DELETE FROM ParkingRecords WHERE UserID = @UserID";
                DBHelper.ExecuteNonQuery(deleteRecordsSql, new SqlParameter("@UserID", userIdToDelete));

                string deleteUserSql = "DELETE FROM Users WHERE UserID = @UserID";
                int rowsAffected = DBHelper.ExecuteNonQuery(deleteUserSql, new SqlParameter("@UserID", userIdToDelete));

                if (rowsAffected > 0) 
                    ShowMessage("用户删除成功！", Color.Green);

                BindUserGrid(txtSearchUser.Text.Trim(),
                             ViewState["SortExpression"] as string,
                             ViewState["SortDirection"] as string);
            }
            catch (Exception ex)
            {
                ShowMessage("删除用户时出错: " + ex.Message, Color.Red);
            }
        }

        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // 保留空方法避免 CS1061
        }


        // export to excel
        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                // 使用和当前 GridView 相同的搜索和排序条件
                string searchTerm = txtSearchUser.Text.Trim();
                string sortExpression = ViewState["SortExpression"] as string ?? "UserID";
                string sortDirection = ViewState["SortDirection"] as string ?? "ASC";

                // 获取数据
                DataTable dt = GetUserData(searchTerm, sortExpression, sortDirection);
                string datetime = DateTime.Now.ToString("yyyyMMddhhmmss");

                if (dt.Rows.Count == 0)
                {
                    ShowMessage("没有数据可导出。", Color.Red);
                    return;
                }

                // 设置响应
                Response.Clear();
                Response.Buffer = true;
                Response.AddHeader("content-disposition", "attachment;filename=Users_"+ datetime + ".xls");
                Response.Charset = "";
                Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

                // 使用 StringWriter + HtmlTextWriter 输出表格（最简单方式）
                using (System.IO.StringWriter sw = new System.IO.StringWriter())
                {
                    using (HtmlTextWriter hw = new HtmlTextWriter(sw))
                    {
                        // 临时 GridView 导出
                        GridView exportGV = new GridView();
                        exportGV.DataSource = dt;
                        exportGV.DataBind();

                        // 导出
                        exportGV.RenderControl(hw);
                        Response.Output.Write(sw.ToString());
                        Response.Flush();
                        Response.End();
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("导出 Excel 出错: " + ex.Message, Color.Red);
            }
        }

        // 必须覆盖此方法，否则 GridView.RenderControl 会报错
        public override void VerifyRenderingInServerForm(Control control)
        {
            // 空实现即可
        }

        // 获取数据（和 BindUserGrid 一样的查询）
        private DataTable GetUserData(string searchTerm, string sortExpression, string sortDirection)
        {
            string sql = "SELECT UserID, Username, FullName, LicensePlate, RegistrationDate, Role FROM Users";
            SqlParameter[] parameters;

            if (!string.IsNullOrEmpty(searchTerm))
            {
                sql += " WHERE Username LIKE @SearchTerm OR FullName LIKE @SearchTerm OR LicensePlate LIKE @SearchTerm";
                parameters = new[] { new SqlParameter("@SearchTerm", $"%{searchTerm}%") };
            }
            else
            {
                parameters = new SqlParameter[0];
            }

            sql += !string.IsNullOrEmpty(sortExpression)
                   ? $" ORDER BY {sortExpression} {sortDirection}"
                   : " ORDER BY UserID ASC";

            return DBHelper.ExecuteQuery(sql, parameters);
        }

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