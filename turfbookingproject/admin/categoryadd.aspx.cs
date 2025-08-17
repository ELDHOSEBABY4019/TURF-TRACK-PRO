using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class categoryadd : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = string.Empty;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();

           
            if (Button1.CommandName == "")
            {
                m1.insertcategory(TextBox1.Text);

                Label1.Text = "Added Successfully";
            }
            TextBox1.Text= string.Empty;
        }        
    }
}