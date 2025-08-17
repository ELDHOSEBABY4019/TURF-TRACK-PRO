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
    public partial class changepassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = string.Empty;
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            string id = (string)Session["session"];
            dt = m1.checkpassword(id);
            if(dt.Rows.Count > 0) 
            {
                string pass= dt.Rows[0]["password"].ToString();
                
                if (pass != TextBox1.Text)
                {
                    Label1.Text = "Your current password is wrong";
                }
                else if(TextBox2.Text!=TextBox3.Text)
                {
                    Label1.Text = "Your password does not match";
                }
                else if(pass == TextBox2.Text)
                {
                    Label1.Text = "You cannot change your new password to a previous password";
                }
                else
                {
                    Label1.Text = "Your password changed successfully";
                    m1.changepassword(id,TextBox2.Text);
                }
            }
            
            
        }
    }
}