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
    public partial class custlogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text= string.Empty;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            dt = m1.custlogin(TextBox1.Text, TextBox2.Text);
            if (dt.Rows.Count > 0)
            {
                string cust = dt.Rows[0]["custid"].ToString();
                Session["session"] = cust;
                TextBox1.Text = string.Empty;
                TextBox2.Text = string.Empty;
                Response.Redirect("customer/selectdistrict.aspx");
            }
            else
            {
                Label1.Text = "Invalid username or password";
            }
        }
        
    }
}