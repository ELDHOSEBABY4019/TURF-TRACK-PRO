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
    public partial class profileeditingpage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (!IsPostBack)
            {
                setdetails();
                Label1.Text = string.Empty;
            }
        }
        public void setdetails()
        {
            /*string tdata = Request.QueryString["command"];
            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.viewselectedturf(tdata);
            Repeater1.DataBind();*/

            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            string str = (string)Session["session"];
            dt = m1.viewprofile(str);
            if (dt.Rows.Count > 0)
            {
                TextBox1.Text = dt.Rows[0]["username"].ToString();
                TextBox2.Text = dt.Rows[0]["mailid"].ToString();
                TextBox3.Text = dt.Rows[0]["phonenum"].ToString();
            }
        }
        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            DataTable dt3 = new DataTable();
            DataTable dt4 = new DataTable();
            string str = (string)Session["session"];
            dt = m1.checkmail(TextBox2.Text);
            dt2 = m1.username(TextBox1.Text);
            dt3 = m1.phonenum(TextBox3.Text);

            dt4 = m1.sameidupdate(str);

            string smemail= dt4.Rows[0]["mailid"].ToString();
            string smusername = dt4.Rows[0]["username"].ToString();
            string smphnum = dt4.Rows[0]["phonenum"].ToString();
            
            if (dt.Rows.Count > 0)
            {
                Label1.Text = "the entered mailid already exist";
            }
            if (dt2.Rows.Count > 0)
            {
                Label1.Text = "the entered username already exist";
            }
            if (dt3.Rows.Count > 0)
            {
                Label1.Text = "the phone number entered already exist";
            }
            else
            {
                m1.updateprofile(TextBox1.Text, TextBox2.Text, TextBox3.Text, str);
                Response.Redirect("profileviewingpage.aspx");
            }
        }

    }
}