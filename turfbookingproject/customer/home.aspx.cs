using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.customer
{
    public partial class home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["session"]==null)
            {
                Response.Redirect("error403.aspx");
            }
            else
            {
                mainclass m1 = new mainclass();
                //string str = Request.QueryString["id"].ToString();
                DataList1.DataSource = m1.datalistturfdata();
                DataList1.DataBind();
            }
           
        }
    }
}