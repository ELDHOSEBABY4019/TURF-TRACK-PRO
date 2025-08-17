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
    public partial class feedback2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //mainclass m = new mainclass();
            //DataTable dt = new DataTable();
            //String str = Request.QueryString["command"].ToString();
            //dt = m.feedbackbooking(str);
            //if(dt.Rows.Count > 0 )
            //{               
            //    string bid= dt.Rows[0]["bid"].ToString();
            //    string custid = dt.Rows[0]["custid"].ToString();
               
            //    m.feedbacksent(bid,custid,TextBox1.Text);
            //}

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m = new mainclass();
            DataTable dt = new DataTable();
            String str = Request.QueryString["command"].ToString();
            dt = m.feedbackbooking(str);
            if (dt.Rows.Count > 0)
            {
                string bid = dt.Rows[0]["bid"].ToString();
                string custid = dt.Rows[0]["custid"].ToString();

                m.feedbacksent(bid, custid, TextBox1.Text);
                Response.Redirect("feedback3.aspx");
            }
            
        }
    }
}