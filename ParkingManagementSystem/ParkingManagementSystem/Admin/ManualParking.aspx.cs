using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem.Admin
{
    public partial class ManualParking : System.Web.UI.Page
    {
        // 定义计费标准：每小时5元
        private const decimal HOURLY_RATE = 5.0m;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadAvailableSpaces();
                BindParkedVehicles();
            }
        }

        // 加载可用车位到下拉列表
        private void LoadAvailableSpaces()
        {
            string sql = "SELECT SpaceID, SpaceNumber FROM ParkingSpaces WHERE IsOccupied = 0 ORDER BY SpaceNumber";
            DataTable dt = DBHelper.ExecuteQuery(sql);
            ddlAvailableSpaces.DataSource = dt;
            ddlAvailableSpaces.DataTextField = "SpaceNumber";
            ddlAvailableSpaces.DataValueField = "SpaceID";
            ddlAvailableSpaces.DataBind();
            ddlAvailableSpaces.Items.Insert(0, new ListItem("-- 请选择一个空闲车位 --", ""));
        }

        // 绑定在场车辆列表
        private void BindParkedVehicles()
        {
            string sql = @"SELECT pr.RecordID, ps.SpaceNumber, u.LicensePlate, pr.EntryTime 
                           FROM ParkingRecords pr 
                           JOIN Users u ON pr.UserID = u.UserID 
                           JOIN ParkingSpaces ps ON pr.SpaceID = ps.SpaceID 
                           WHERE pr.ExitTime IS NULL 
                           ORDER BY pr.EntryTime";
            DataTable dt = DBHelper.ExecuteQuery(sql);
            gvParkedVehicles.DataSource = dt;
            gvParkedVehicles.DataBind();
        }

        // 手动入场按钮点击事件
        protected void btnManualEntry_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlAvailableSpaces.SelectedValue))
            {
                ShowMessage("请选择一个有效的车位！", Color.Red);
                return;
            }

            int spaceId = Convert.ToInt32(ddlAvailableSpaces.SelectedValue);
            string licensePlate = txtEntryLicensePlate.Text.Trim();
            int userId;

            // 查找与车牌关联的用户，如果找不到，则使用'cash_user'
            string findUserSql = "SELECT UserID FROM Users WHERE LicensePlate = @LicensePlate";
            var dtUser = DBHelper.ExecuteQuery(findUserSql, new SqlParameter("@LicensePlate", licensePlate));

            if (dtUser.Rows.Count > 0)
            {
                userId = Convert.ToInt32(dtUser.Rows[0]["UserID"]);
            }
            else
            {
                // 使用我们预设的现金/临时用户
                string findCashUserSql = "SELECT UserID FROM Users WHERE Username = 'cash_user'";
                var dtCashUser = DBHelper.ExecuteQuery(findCashUserSql);
                if (dtCashUser.Rows.Count > 0)
                {
                    userId = Convert.ToInt32(dtCashUser.Rows[0]["UserID"]);
                }
                else
                {
                    ShowMessage("错误：未找到'cash_user'临时账户，请先在数据库中创建。", Color.Red);
                    return;
                }
            }

            // 使用事务确保数据一致性
            // 简单起见，这里分步执行。在生产环境中，应将以下两步放入一个数据库事务中。
            try
            {
                // 1. 创建停车记录
                string createRecordSql = "INSERT INTO ParkingRecords (SpaceID, UserID, EntryTime) VALUES (@SpaceID, @UserID, GETDATE())";
                SqlParameter[] recordParams = {
                    new SqlParameter("@SpaceID", spaceId),
                    new SqlParameter("@UserID", userId)
                };
                DBHelper.ExecuteNonQuery(createRecordSql, recordParams);

                // 2. 更新车位状态
                string updateSpaceSql = "UPDATE ParkingSpaces SET IsOccupied = 1 WHERE SpaceID = @SpaceID";
                DBHelper.ExecuteNonQuery(updateSpaceSql, new SqlParameter("@SpaceID", spaceId));

                ShowMessage($"车辆 {licensePlate} 已成功停入 {ddlAvailableSpaces.SelectedItem.Text} 车位。", Color.Green);

                // 刷新页面数据
                txtEntryLicensePlate.Text = "";
                LoadAvailableSpaces();
                BindParkedVehicles();
            }
            catch (Exception ex)
            {
                ShowMessage("入场操作失败：" + ex.Message, Color.Red);
            }
        }

        // 在场车辆列表的按钮点击事件
        protected void gvParkedVehicles_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "ManualExit")
            {
                int recordId = Convert.ToInt32(e.CommandArgument);

                try
                {
                    // 1. 获取记录详情
                    string getRecordSql = "SELECT SpaceID, EntryTime FROM ParkingRecords WHERE RecordID = @RecordID";
                    var dtRecord = DBHelper.ExecuteQuery(getRecordSql, new SqlParameter("@RecordID", recordId));
                    if (dtRecord.Rows.Count == 0)
                    {
                        ShowMessage("找不到该停车记录。", Color.Red);
                        return;
                    }

                    int spaceId = Convert.ToInt32(dtRecord.Rows[0]["SpaceID"]);
                    DateTime entryTime = Convert.ToDateTime(dtRecord.Rows[0]["EntryTime"]);
                    DateTime exitTime = DateTime.Now;

                    // 2. 计算费用 (向上取整小时 * 单价)
                    TimeSpan duration = exitTime - entryTime;
                    decimal fee = Math.Ceiling((decimal)duration.TotalHours) * HOURLY_RATE;

                    // 3. 更新停车记录
                    string updateRecordSql = "UPDATE ParkingRecords SET ExitTime = @ExitTime, Fee = @Fee WHERE RecordID = @RecordID";
                    SqlParameter[] recordParams = {
                        new SqlParameter("@ExitTime", exitTime),
                        new SqlParameter("@Fee", fee),
                        new SqlParameter("@RecordID", recordId)
                    };
                    DBHelper.ExecuteNonQuery(updateRecordSql, recordParams);

                    // 4. 更新车位状态
                    string updateSpaceSql = "UPDATE ParkingSpaces SET IsOccupied = 0 WHERE SpaceID = @SpaceID";
                    DBHelper.ExecuteNonQuery(updateSpaceSql, new SqlParameter("@SpaceID", spaceId));

                    ShowMessage($"车辆已成功出场，停车时长 {duration.Hours}小时{duration.Minutes}分钟，应收费用: {fee:F2} 元。", Color.DarkBlue);

                    // 刷新页面数据
                    LoadAvailableSpaces();
                    BindParkedVehicles();
                }
                catch (Exception ex)
                {
                    ShowMessage("出场操作失败：" + ex.Message, Color.Red);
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