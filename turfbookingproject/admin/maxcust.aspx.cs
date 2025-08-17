using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class maxcust : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                RangeValidator1.MaximumValue = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd");
                RangeValidator2.MaximumValue = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd");
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();

            DateTime d1 = DateTime.Parse(TextBox1.Text);
            DateTime d2 = DateTime.Parse(TextBox2.Text);
            if (d1 > d2)
            {
                Response.Redirect("error404admin.aspx");
            }
            else
            {
                dt = m1.maxcustreport(TextBox1.Text, TextBox2.Text);                
                Repeater1.DataSource = dt;
                Repeater1.DataBind();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;
        }
    }
}