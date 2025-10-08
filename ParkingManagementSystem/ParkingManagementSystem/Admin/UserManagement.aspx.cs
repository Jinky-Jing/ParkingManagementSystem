using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem.Admin
{
    public partial class UserManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindUserGrid();
            }
        }

        private void BindUserGrid(string searchTerm = "")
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

                sql += " ORDER BY UserID ASC";

                DataTable dt = DBHelper.ExecuteQuery(sql, parameters);
                gvUsers.DataSource = dt;
                gvUsers.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("加载用户列表失败: " + ex.Message, Color.Red);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvUsers.PageIndex = 0; // 重置到第一页
            BindUserGrid(txtSearchUser.Text.Trim());
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchUser.Text = "";
            gvUsers.PageIndex = 0;
            BindUserGrid();
        }

        protected void gvUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvUsers.PageIndex = e.NewPageIndex;
            BindUserGrid(txtSearchUser.Text.Trim());
        }

        // 当点击行内按钮时触发
        protected void gvUsers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            // 此处我们主要使用 OnRowDeleting 事件，但保留此方法以备将来扩展（如“编辑”功能）
        }

        // 当 CommandName="Delete" 的按钮被点击时触发
        protected void gvUsers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                // 从GridView的DataKeys集合中获取用户ID，这比CommandArgument更安全
                int userIdToDelete = Convert.ToInt32(gvUsers.DataKeys[e.RowIndex].Value);

                // **非常重要**: 在删除用户之前，必须先删除与其关联的所有停车记录
                string deleteRecordsSql = "DELETE FROM ParkingRecords WHERE UserID = @UserID";
                DBHelper.ExecuteNonQuery(deleteRecordsSql, new SqlParameter("@UserID", userIdToDelete));

                // 现在可以安全地删除用户了
                string deleteUserSql = "DELETE FROM Users WHERE UserID = @UserID";
                int rowsAffected = DBHelper.ExecuteNonQuery(deleteUserSql, new SqlParameter("@UserID", userIdToDelete));

                if (rowsAffected > 0)
                {
                    ShowMessage("用户删除成功！", Color.Green);
                }

                // 重新绑定数据以刷新列表
                BindUserGrid(txtSearchUser.Text.Trim());
            }
            catch (Exception ex)
            {
                ShowMessage("删除用户时出错: " + ex.Message, Color.Red);
            }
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