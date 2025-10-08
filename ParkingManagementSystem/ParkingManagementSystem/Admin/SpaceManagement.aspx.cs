using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem.Admin
{
    public partial class SpaceManagement : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindSpacesGrid();
            }
        }

        private void BindSpacesGrid()
        {
            try
            {
                string sql = "SELECT SpaceID, SpaceNumber, LocationArea, IsOccupied FROM ParkingSpaces ORDER BY LocationArea, SpaceNumber";
                DataTable dt = DBHelper.ExecuteQuery(sql);
                gvSpaces.DataSource = dt;
                gvSpaces.DataBind();
            }
            catch (Exception ex)
            {
                ShowMessage("加载车位列表失败: " + ex.Message, Color.Red);
            }
        }

        protected void btnAddNewSpace_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            // 执行AddSpace验证组的验证
            Page.Validate("AddSpace");
            
            // 检查验证结果
            if (!Page.IsValid) return;

            string spaceNumber = txtNewSpaceNumber.Text.Trim();
            string locationArea = txtNewLocationArea.Text.Trim();

            try
            {
                string sql = "INSERT INTO ParkingSpaces (SpaceNumber, LocationArea, IsOccupied) VALUES (@SpaceNumber, @LocationArea, 0)";
                SqlParameter[] parameters = {
                    new SqlParameter("@SpaceNumber", spaceNumber),
                    new SqlParameter("@LocationArea", locationArea)
                };
                DBHelper.ExecuteNonQuery(sql, parameters);
                ShowMessage("新车位添加成功！", Color.Green);
                txtNewSpaceNumber.Text = "";
                txtNewLocationArea.Text = "";
                BindSpacesGrid(); // 刷新列表
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // 唯一键冲突
                    ShowMessage("添加失败：该车位编号已存在。", Color.Red);
                else
                    ShowMessage("数据库错误: " + ex.Message, Color.Red);
            }
        }

        protected void gvSpaces_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                bool isOccupied = Convert.ToBoolean(DataBinder.Eval(e.Row.DataItem, "IsOccupied"));
                Label lblStatus = (Label)e.Row.FindControl("lblStatus");

                if (isOccupied)
                {
                    lblStatus.Text = "已占用";
                    lblStatus.CssClass = "status-occupied";
                }
                else
                {
                    lblStatus.Text = "可用";
                    lblStatus.CssClass = "status-available";
                }
            }
        }

        protected void gvSpaces_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ToggleStatus")
            {
                // 注意：一个更健壮的系统应检查该车位是否有活跃的停车记录，
                // 防止将一个正在被使用的车位手动设置为空闲。此处为简化实现。
                try
                {
                    string[] args = e.CommandArgument.ToString().Split(',');
                    int spaceId = Convert.ToInt32(args[0]);
                    bool currentStatus = Convert.ToBoolean(args[1]);

                    // 切换状态
                    bool newStatus = !currentStatus;

                    string sql = "UPDATE ParkingSpaces SET IsOccupied = @NewStatus WHERE SpaceID = @SpaceID";
                    SqlParameter[] parameters = {
                        new SqlParameter("@NewStatus", newStatus),
                        new SqlParameter("@SpaceID", spaceId)
                    };

                    DBHelper.ExecuteNonQuery(sql, parameters);
                    ShowMessage("状态切换成功！", Color.Green);
                    BindSpacesGrid(); // 刷新
                }
                catch (Exception ex)
                {
                    ShowMessage("操作失败: " + ex.Message, Color.Red);
                }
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