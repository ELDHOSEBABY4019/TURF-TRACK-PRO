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
    public partial class bookingp2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["session"] == null)
            {
                Response.Redirect("error403.aspx");
            }
            else
            {
                mainclass cls = new mainclass();
                DataTable dt = new DataTable();
                string s1 = Session["session1"].ToString();
                string s2 = Session["session2"].ToString();
                //Label3.Text = (string)Session["session1"];
                //Label4.Text = (string)Session["session2"];

                dt = cls.getturfdata(s1, s2);
                if (dt.Rows.Count > 0)
                {
                    Label3.Text = dt.Rows[0]["districtname"].ToString();
                    Label4.Text = dt.Rows[0]["categoryname"].ToString();
                }
                DataList1.DataSource = dt;
                DataList1.DataBind();
            }
            
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            string b = ((LinkButton)(sender)).CommandArgument.ToString();            
            Response.Redirect("bookingp3.aspx?command=" + b);            
        }
    }
}