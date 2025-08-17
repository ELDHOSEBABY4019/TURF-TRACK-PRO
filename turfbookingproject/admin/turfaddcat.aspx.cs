using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class turfaddcat : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                setdetails();

                mainclass m3 = new mainclass();
                DropDownList1.DataSource = m3.getcategory();
                DropDownList1.DataTextField = "categoryname";
                DropDownList1.DataValueField = "categoryid";
                DropDownList1.DataBind();

                Label9.Text=string.Empty;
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
                TextBox1.Text = Dt.Rows[0]["turfname"].ToString();

                TextBox2.Text = Dt.Rows[0]["districtname"].ToString();
                Label2.Text = Dt.Rows[0]["district"].ToString();
                TextBox3.Text = Dt.Rows[0]["placename"].ToString();
                TextBox4.Text = Dt.Rows[0]["pincode"].ToString();
                
                DropDownList1.SelectedValue = Dt.Rows[0]["category"].ToString();                
                TextBox6.Text = Dt.Rows[0]["price"].ToString();
                //TextBox7.Text = Dt.Rows[0]["wtime"].ToString();
                //Image1.ImageUrl = "data:image/png;base64," + Convert.ToBase64String((byte[])Dt.Rows[0]["dimage"], 0, ((byte[])Dt.Rows[0]["dimage"]).Length);
                
                TextBox8.Text = Dt.Rows[0]["phno"].ToString();
                
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1= new mainclass();
            DataTable dt= new DataTable();
            DataTable dt2 = new DataTable();
            byte[] imgByte = null;
            HttpPostedFile File = FileUpload1.PostedFile;
            string td = Request.QueryString["command"];
            dt = m1.viewdturfdetails(td);
            string tdata = dt.Rows[0]["turfid"].ToString();
            string tdata1 = dt.Rows[0]["turfname"].ToString();
            string pin = dt.Rows[0]["pincode"].ToString();

            if (File.ContentLength > 0)
            {
                imgByte = new byte[File.ContentLength];
                File.InputStream.Read(imgByte, 0, File.ContentLength);

            }
            dt2 = m1.alreadyexist(tdata1, pin, DropDownList1.SelectedValue);
            if (dt2.Rows.Count > 0)
            {
                Label9.Text = "*This category is already existing in turf";
            }
            else
            {
                m1.insertturf(TextBox1.Text, Label2.Text, TextBox3.Text, TextBox4.Text, DropDownList1.SelectedValue, TextBox6.Text, imgByte, TextBox8.Text);
                Label9.Text = "Added Successfully";
            }
            
        }
    }
}