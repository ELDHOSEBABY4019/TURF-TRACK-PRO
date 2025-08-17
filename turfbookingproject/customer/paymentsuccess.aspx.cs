using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace turfbookingproject.customer
{
    public partial class paymentsuccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["session"] == null)
            {
                Response.Redirect("error403.aspx");
            }
            else
            {
                setdetails();
            }            
        }
        public void setdetails()
        {
            mainclass cls = new mainclass();
            DataTable Dt = new DataTable();
            DataTable Dt2 = new DataTable();
            //string bookingid = (string)Session["turf"];


            Dt = cls.paysuccess();
            if (Dt.Rows.Count > 0)
            {
                string cust = (string)Session["session"];
                string s1= Dt.Rows[0]["bid"].ToString();
                Dt2=cls.showbookingdetails(s1,cust);
                if (Dt2.Rows.Count > 0)
                {
                    Label1.Text = Dt2.Rows[0]["bid"].ToString();
                    Label2.Text = Dt2.Rows[0]["gamedate"].ToString();
                    Label3.Text = Dt2.Rows[0]["rate"].ToString();
                    Label4.Text = Dt2.Rows[0]["timeshow"].ToString();
                    Label5.Text = Dt2.Rows[0]["turfname"].ToString();
                }



            }

            
        }
    }
}