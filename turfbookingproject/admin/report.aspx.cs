using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class report : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                setdetails();
                
                RangeValidator1.MaximumValue = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd");

                
                RangeValidator2.MaximumValue = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd");
            }
        }


        public void setdetails() 
        {
            mainclass cls = new mainclass();
            DataTable dt3 = new DataTable();

            Repeater1.DataSource = cls.bookinghistory();
            Repeater1.DataBind();

            dt3 = cls.bookinghistoryno();
            if(dt3.Rows.Count>0)
            {
                Label1.Text = dt3.Rows[0]["nob"].ToString();
            }
        }
        protected void btn_view_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string bdata = bt.CommandName;
            Response.Redirect("viewbookingbill.aspx?command=" + bdata);
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();            
            DataTable dt= new DataTable();
            DataTable dt2 = new DataTable();

            DateTime d1 = DateTime.Parse(TextBox1.Text);
            DateTime d2 = DateTime.Parse(TextBox2.Text);
            if(d1>d2)
            {                
                Response.Redirect("error404admin.aspx");
            }
            else
            {                
                dt = m1.datewisebookreport(TextBox1.Text, TextBox2.Text);
                dt2 = m1.datewisebookreportno(TextBox1.Text, TextBox2.Text);
                Repeater1.DataSource = dt;
                Repeater1.DataBind();
            }
            

            if(dt2.Rows.Count>0)
            {
                Label1.Text = dt2.Rows[0]["nob"].ToString();
            }
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;
            setdetails();
        }
    }
}