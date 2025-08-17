using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class dailyreports : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {           
            string a = DateTime.UtcNow.ToString("yyyy-MM-dd");
            mainclass m1 = new mainclass();           
            DataTable dt= new DataTable();
            DataTable dt3 = new DataTable();
            Repeater1.DataSource = m1.dailyreport(a);
            Repeater1.DataBind();

            dt=m1.dailyreportamount(a);
            if(dt.Rows.Count>0)
            {
                Label1.Text = dt.Rows[0]["total_amount"].ToString();
            }
            dt3 = m1.dailyreportnobook(a);
            if (dt3.Rows.Count > 0)
            {
                Label2.Text = dt3.Rows[0]["nob"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();

            Repeater1.DataSource = m1.dailyreport(TextBox1.Text);
            Repeater1.DataBind();

            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            dt2 = m1.dailyreportamount(TextBox1.Text);
            dt3 = m1.dailyreportnobook(TextBox1.Text);
            if (dt2.Rows.Count > 0)
            {
                Label1.Text = dt2.Rows[0]["total_amount"].ToString();
            }            
            if (dt3.Rows.Count > 0)
            {
                Label2.Text = dt3.Rows[0]["nob"].ToString();
            }
        }
    }
}