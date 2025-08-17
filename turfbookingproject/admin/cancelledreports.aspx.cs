using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class cancelledreports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                mainclass cls = new mainclass();

                Repeater1.DataSource = cls.cancelhistory();
                Repeater1.DataBind();
            }           
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();

            DataTable dt = new DataTable();
            dt = m1.datewisecancelreport(TextBox1.Text, TextBox2.Text);

            DateTime d1 = DateTime.Parse(TextBox1.Text);
            DateTime d2 = DateTime.Parse(TextBox2.Text);
            if (d1 > d2)
            {
                Response.Redirect("error404admin.aspx");
            }
            else
            {
                Repeater1.DataSource = dt;
                Repeater1.DataBind();
            }            
        }
    }
}