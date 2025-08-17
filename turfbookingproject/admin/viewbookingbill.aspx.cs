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
    public partial class viewbookingbill : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                setdetails();
            }            
        }
        public void setdetails()
        {
            mainclass m = new mainclass();
            DataTable Dt = new DataTable();
            String str = Request.QueryString["command"].ToString();
           
            Dt= m.bookinghistorybill(str);
            Label1.Text= Dt.Rows[0]["username"].ToString();
            Label2.Text = Dt.Rows[0]["placename"].ToString();

            Label3.Text = Dt.Rows[0]["phonenum"].ToString();
            Label4.Text = Dt.Rows[0]["turfname"].ToString();
            Label5.Text = Dt.Rows[0]["currentdate"].ToString();
            Label6.Text = Dt.Rows[0]["gamedate"].ToString();
            Label7.Text = Dt.Rows[0]["timeshow"].ToString();
            Label8.Text = Dt.Rows[0]["rate"].ToString();
        }
    }
}