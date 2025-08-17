using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.customer
{
    public partial class profileviewingpage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                setdetails();
            }
        }
        public void setdetails()
        {
            /*string tdata = Request.QueryString["command"];
            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.viewselectedturf(tdata);
            Repeater1.DataBind();*/

            mainclass m1 = new mainclass();
            DataTable dt=new DataTable();
            String str = (string)Session["session"];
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
            Response.Redirect("profileeditingpage.aspx");
        }
    }
}