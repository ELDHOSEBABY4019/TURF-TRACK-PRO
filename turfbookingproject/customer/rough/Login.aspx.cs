using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.customer
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            dt = m1.custlogin(TextBox1.Text, TextBox2.Text);
            if (dt.Rows.Count > 0)
            {
                Label1.Text = "Login Successful";
                Response.Redirect("selectdistrict.aspx");
            }
            else
            {
                Label1.Text = "Invalid username or password";
            }
        }

        protected void RadioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}