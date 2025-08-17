using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.customer
{
    public partial class bookinghistory : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["session"] == null)
            {
                Response.Redirect("error403.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    mainclass cls = new mainclass();

                    string cust = (string)Session["session"];

                    Repeater1.DataSource = cls.bookinghistory1(cust);
                    Repeater1.DataBind();


                    Repeater2.DataSource = cls.cancelhistory(cust);
                    Repeater2.DataBind();
                }
            }           

        }
    }
}