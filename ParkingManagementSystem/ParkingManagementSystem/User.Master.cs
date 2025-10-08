using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem
{
    public partial class UserMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 在母版页的Page_Load事件中检查Session
            // 如果用户未登录，则强制跳转到登录页面
            // 这样所有使用此母版页的页面都会受到保护
            if (Session["UserID"] == null || Session["Role"] == null || Session["Role"].ToString() != "User")
            {
                Response.Redirect("~/Login.aspx");
            }
        }

        /// <summary>
        /// “安全退出”按钮的点击事件处理程序
        /// </summary>
        protected void lbLogout_Click(object sender, EventArgs e)
        {
            // 清除所有的Session变量
            Session.Clear();
            // 放弃当前会话
            Session.Abandon();
            // 跳转回登录页面
            Response.Redirect("~/Login.aspx");
        }
    }
}