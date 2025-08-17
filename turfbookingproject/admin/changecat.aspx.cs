using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class changecat : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text= string.Empty;
            if (!IsPostBack)
            {
                setdetails();

                mainclass m3 = new mainclass();
                DropDownList1.DataSource = m3.getcategory();
                DropDownList1.DataTextField = "categoryname";
                DropDownList1.DataValueField = "categoryid";
                DropDownList1.DataBind();

            }
        }
        public void setdetails()
        {
            mainclass cls = new mainclass();
            DataTable Dt = new DataTable();
            string tdata = Request.QueryString["command"];
            Dt = cls.viewdturfdetails1(tdata);
           
            if (Dt.Rows.Count > 0)
            {
                DropDownList1.SelectedValue = Dt.Rows[0]["category"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            string td = Request.QueryString["command"];
            dt = m1.viewdturfdetails(td);
            string tdata = dt.Rows[0]["turfid"].ToString();
            string tdata1 = dt.Rows[0]["turfname"].ToString();
            string pin = dt.Rows[0]["pincode"].ToString();

            dt2 = m1.alreadyexist(tdata1,pin,DropDownList1.SelectedValue);
            if(dt2.Rows.Count > 0) 
            {
                Label1.Text = "*This category is already existing in turf";
            }
            else
            {
                m1.updatechangecat(tdata, DropDownList1.SelectedValue);
                Response.Redirect("turfshowdetails.aspx");
            }

            
            
        }
    }
}