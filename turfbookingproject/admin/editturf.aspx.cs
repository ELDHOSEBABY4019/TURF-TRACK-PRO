using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class editturf : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                setdetails();
                bind1();
            }
        }
        public void bind1()
        {
            //mainclass m1 = new mainclass();
            //DropDownList1.DataSource = m1.gettname();
            //DropDownList1.DataTextField = "tname";
            //DropDownList1.DataValueField = "tid";
            //DropDownList1.DataBind();   

            mainclass m2 = new mainclass();
            DropDownList2.DataSource = m2.getdistrict();
            DropDownList2.DataTextField = "districtname";
            DropDownList2.DataValueField = "districtid";
            DropDownList2.DataBind();

            //mainclass m3 = new mainclass();
            //DropDownList3.DataSource = m3.getcategory();
            //DropDownList3.DataTextField = "categoryname";
            //DropDownList3.DataValueField = "categoryid";
            //DropDownList3.DataBind();
        }

        public void setdetails()
        {
            mainclass cls=new mainclass();
            DataTable Dt = new DataTable();
            string tdata = Request.QueryString["command"];
            Dt = cls.viewdturfdetails(tdata);
            if(Dt.Rows.Count>0)
            {
                
                TextBox7.Text = Dt.Rows[0]["turfname"].ToString();

                DropDownList2.SelectedValue = Dt.Rows[0]["district"].ToString();
                TextBox1.Text = Dt.Rows[0]["placename"].ToString();
                TextBox2.Text = Dt.Rows[0]["pincode"].ToString();
                Label1.Text= Dt.Rows[0]["pincode"].ToString();
                Label2.Text = Dt.Rows[0]["category"].ToString();
                Label3.Text = Dt.Rows[0]["categoryname"].ToString();                
                TextBox4.Text = Dt.Rows[0]["price"].ToString();
                //TextBox5.Text = Dt.Rows[0]["wtime"].ToString();
                Image1.ImageUrl = "data:image/png;base64," + Convert.ToBase64String((byte[])Dt.Rows[0]["dimage"], 0, ((byte[])Dt.Rows[0]["dimage"]).Length);
                Session["image"] = Image1.ImageUrl;

                
                TextBox6.Text = Dt.Rows[0]["phno"].ToString();


                Button1.CommandName = Dt.Rows[0]["turfid"].ToString();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();            
            DataTable dt = new DataTable();
            string td = Request.QueryString["command"];
            dt = m1.viewdturfdetails(td);
            string tdata = dt.Rows[0]["turfid"].ToString();
            byte[] imgByte = null;

            HttpPostedFile File = FileUpload1.PostedFile;
            if (File.ContentLength > 0)
            {
                imgByte = new byte[File.ContentLength];
                File.InputStream.Read(imgByte, 0, File.ContentLength);
                m1.updateturfimg(TextBox7.Text,DropDownList2.SelectedValue,TextBox1.Text,TextBox2.Text,TextBox4.Text,imgByte,TextBox6.Text,tdata,Label1.Text);
                Response.Redirect("turfshowdetails.aspx");
            }
            else
            {
                m1.updateturfdata(TextBox7.Text, DropDownList2.SelectedValue, TextBox1.Text, TextBox2.Text,TextBox4.Text,TextBox6.Text,tdata,Label1.Text);
                Response.Redirect("turfshowdetails.aspx");
            }            
        }        
    } 
}