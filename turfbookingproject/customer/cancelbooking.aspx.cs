using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.customer
{
    public partial class cancelbooking : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mainclass cls = new mainclass();

                string cust = (string)Session["session"];

                string currentdate = DateTime.UtcNow.ToString("yyyy-MM-dd");

                Repeater1.DataSource = cls.bookinghistory2(cust,currentdate);
                Repeater1.DataBind();
            }
        }
        protected void cancelbooking_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            mainclass cls = new mainclass();
            DataTable Dt = new DataTable();

            string currentdate = DateTime.UtcNow.ToString("yyyy-MM-dd");


            Dt = cls.cancelbooking(bt.CommandName,currentdate);
           
            mainclass m1 = new mainclass();

            string cust = (string)Session["session"];

            /*Convert.ToString(DateTime.Today); */                        
            /*DateTime.UtcNow.ToString("MM-dd-yyyy");*/
            //Repeater1.DataSource = m1.bookinghistory2(cust);
            //Repeater1.DataBind();

            Response.Redirect("cancellationsuccessful.aspx");
        }


    }
}