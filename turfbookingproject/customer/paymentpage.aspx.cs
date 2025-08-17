using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.customer
{
    public partial class paymentpage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = (string)Session["p6"];
            Label2.Text = (string)Session["p6"];
            Label3.Text = string.Empty;
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            Response.Redirect("home.aspx");
        }
        protected void Button2_Click(object sender, EventArgs e)
        {            

            mainclass m2 = new mainclass();
            //DataTable Dt = new DataTable();
            string p1 = (string)Session["p1"];
            string p2 = (string)Session["p2"];
            string p3 = (string)Session["p3"];
            string p4 = (string)Session["p4"];
            string p5 = (string)Session["p5"];
            string p6 = (string)Session["p6"];
            string p7 = (string)Session["p7"];
            string p8 = (string)Session["p8"];

            if(TextBox2.Text.Length == 16)
            {
                m2.bookturf(p1, p2, p3, p4, p5, p6, p7, p8);
                Response.Redirect("paymentsuccess.aspx");
            }
            else
            {
                Label3.Text = "Enter a valid card number";
            }
            
        }
    }
}