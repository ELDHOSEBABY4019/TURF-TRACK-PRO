using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace turfbookingproject.admin
{
    public partial class admindashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                
                mainclass cls = new mainclass();
                DataTable dt,dt2,dt3,dt4,dt5,dt6 = new DataTable();                
                dt = cls.turfcount();
                if (dt.Rows.Count > 0)
                {
                    Label1.Text = dt.Rows[0]["turfcount"].ToString();
                     
                }
                dt2 = cls.custcount();
                if (dt2.Rows.Count > 0)
                {
                    Label2.Text = dt2.Rows[0]["custcount"].ToString();

                }
                dt3 = cls.bookingcount();
                if (dt3.Rows.Count > 0)
                {
                    Label3.Text = dt3.Rows[0]["bookingcount"].ToString();

                }
                dt4 = cls.feedbackcount();
                if (dt4.Rows.Count > 0)
                {
                    Label4.Text = dt4.Rows[0]["feedbackcount"].ToString();
                }
                dt5 = cls.amounttotal();
                if (dt5.Rows.Count > 0)
                {
                    Label5.Text = dt5.Rows[0]["totalamount"].ToString();

                }
                dt6 = cls.cancelcount();
                if (dt6.Rows.Count > 0)
                {
                    Label6.Text = dt6.Rows[0]["cancelcount"].ToString();

                }

            }
        }
    }
}