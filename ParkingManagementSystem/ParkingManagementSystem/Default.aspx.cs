using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ParkingManagementSystem
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // 当任何用户访问网站根目录(例如 http://localhost:xxxx/)时，
            // 此页面会加载，并立即将他们重定向到登录页面。
            Response.Redirect("~/Login.aspx");
        }
    }
}