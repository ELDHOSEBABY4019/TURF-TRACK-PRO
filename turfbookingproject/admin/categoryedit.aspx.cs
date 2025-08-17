using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class categoryedit : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                setcategorydetails();
                Label1.Text = string.Empty;
            }
        }
        public void setcategorydetails()
        {
            mainclass cls = new mainclass();
            DataTable Dt = new DataTable();
            string tdata = Request.QueryString["command"];
            Dt = cls.viewcategorydetails(tdata);
            if (Dt.Rows.Count > 0)
            {                
                TextBox1.Text = Dt.Rows[0]["categoryname"].ToString();
                //Image1.ImageUrl = "data:image/png;base64," + Convert.ToBase64String((byte[])Dt.Rows[0]["cimage"], 0, ((byte[])Dt.Rows[0]["cimage"]).Length);

                Button1.CommandName = Dt.Rows[0]["categoryid"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1=new mainclass();          
            DataTable dt=new DataTable();           
            string cd = Request.QueryString["command"];
            dt=m1.viewcategorydetails(cd);
            string cdata = dt.Rows[0]["categoryid"].ToString();
           // byte[] imgByte = null;          
            
           
                m1.updatecategory(TextBox1.Text, cdata);
                Response.Redirect("categoryshow.aspx");
           

                

            Label1.Text = "Updation Successful";
        }
    }
}