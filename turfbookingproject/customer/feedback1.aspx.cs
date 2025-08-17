using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.customer
{
    public partial class feedback1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {

                mainclass cls = new mainclass();
                string cust = (string)Session["session"];
                
                string currentdate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                Repeater1.DataSource = cls.bookinghistory3(cust,currentdate);
                Repeater1.DataBind();
            }
        }
        protected void feebackid_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string tdata = bt.CommandName;
            Response.Redirect("feedback2.aspx?command=" + tdata);
        }
    }
}