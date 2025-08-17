using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace turfbookingproject.customer
{
    public partial class selectdistrict : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                mainclass m1 = new mainclass();
                DropDownList1.DataSource = m1.getdistrict();
                DropDownList1.DataTextField = "districtname";
                DropDownList1.DataValueField = "districtid";
                DropDownList1.DataBind();


                mainclass m2 = new mainclass();
                DropDownList2.DataSource = m1.getcategory();
                DropDownList2.DataTextField = "categoryname";
                DropDownList2.DataValueField = "categoryid";
                DropDownList2.DataBind();

                Label1.Text = string.Empty;
            }
            
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            //mainclass m1 = new mainclass();
            //DataTable dt = new DataTable();
            //dt = m1.selectdistrict(DropDownList1.SelectedValue);
            //DropDownList1.SelectedValue = dt.Rows[0]["districtid"].ToString();
            //if (dt.Rows.Count > 0)
            //{
            //    string disid = dt.Rows[0]["districtid"].ToString();
            //    Session["session1"] = disid;                
            //    Response.Redirect("selectcategory.aspx");
            //}

            /*string dis = "distrcit";
            Session["sess"] = dis;
            string ret = (string)Session["sess"];*/
            if (DropDownList1.SelectedIndex==0)
            {
                Label1.Text = "Choose a District";
            }
            else if(DropDownList1.SelectedIndex == 0)
            {
                Label1.Text = "Choose a Category";
            }
            else
            {
                Session["session1"] = DropDownList1.SelectedValue;
                Session["session2"] = DropDownList2.SelectedValue;
                Response.Redirect("bookingp2.aspx");
            }
            
        }

        
    }
}