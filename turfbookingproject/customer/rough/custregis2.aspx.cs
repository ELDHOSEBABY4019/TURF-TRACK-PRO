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
    public partial class custregis2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = string.Empty;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();

            dt = m1.checkmail(TextBox2.Text);
            dt2 = m1.username(TextBox1.Text);

            if (dt.Rows.Count > 0)
            {
                Label1.Text = "the entered mailid already exist";
            }
            else if (dt2.Rows.Count > 0)
            {
                Label1.Text = "the username already exist";
            }
            else
            {
                if (TextBox3.Text == TextBox4.Text)
                {
                    //m1.insertcustdt(TextBox1.Text, TextBox2.Text, TextBox3.Text, TextBox4.Text, TextBox5.Text);
                    TextBox1.Text = string.Empty;
                    TextBox2.Text = string.Empty;
                    TextBox3.Text = string.Empty;
                    TextBox4.Text = string.Empty;
                    TextBox5.Text = string.Empty;

                    Label1.Text = "Registered Successfully";

                }
                else
                {
                    Label1.Text = "Your password doesn't match with confirm password";
                }
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;
            TextBox3.Text = string.Empty;
            TextBox4.Text = string.Empty;
            TextBox5.Text = string.Empty;
        }
        
    }
}
