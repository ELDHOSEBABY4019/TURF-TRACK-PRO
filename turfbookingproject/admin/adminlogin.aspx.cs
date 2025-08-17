using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class adminlogin : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
            Label1.Text = string.Empty;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            dt = m1.adminlogin(TextBox1.Text, TextBox2.Text);
            if (dt.Rows.Count > 0)
            {
                string str1 = dt.Rows[0]["adminid"].ToString();
                string str2 = dt.Rows[0]["adminpassword"].ToString();
                if (string.Equals(TextBox1.Text, str1) && string.Equals(TextBox2.Text, str2))
                {

                   
                    Response.Redirect("admindashboard.aspx");
                }
                else
                {
                    
                    Label1.Text = "Wrong username or password";
                }
                
            }           
        }
    }
}