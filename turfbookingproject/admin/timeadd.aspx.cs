using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class timeadd : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.gettime();
            Repeater1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();

            if (Button1.CommandName == "")
            {
                m1.inserttime(TextBox1.Text);
            }
            else
            {
                m1.updatecategory(TextBox1.Text, Button1.CommandName);
            }
            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.gettime();
            Repeater1.DataBind();

            TextBox1.Text = string.Empty;
        }
    }
}