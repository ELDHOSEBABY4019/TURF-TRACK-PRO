using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class turfadding : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Label1.Text = string.Empty;
            Label2.Text = string.Empty;
            Label3.Text = string.Empty;
            if (!IsPostBack)
            {                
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

            mainclass m3 = new mainclass();
            DropDownList3.DataSource = m2.getcategory();
            DropDownList3.DataTextField = "categoryname";
            DropDownList3.DataValueField = "categoryid";
            DropDownList3.DataBind();           

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            byte[] imgByte = null;
            HttpPostedFile File = FileUpload1.PostedFile;
            
            DataTable dt2 = new DataTable();
            string pin = TextBox3.Text;

            dt2 = m1.alreadyexistingpincode(pin);

            if (DropDownList2.SelectedIndex == 0)
            {
                Label2.Text = "Choose a District";
            }
            else if (DropDownList3.SelectedIndex == 0)
            {
                Label3.Text = "Choose a Category";
            }
            else if(dt2.Rows.Count>0)
            {
                Label1.Text = "Entered pincode all ready have a turf";
            }
            else
            {
                if (File.ContentLength > 0)
                {
                    imgByte = new byte[File.ContentLength];
                    File.InputStream.Read(imgByte, 0, File.ContentLength);

                }
                if (Button1.CommandName == "")
                {
                    m1.insertturf(TextBox8.Text, DropDownList2.SelectedValue, TextBox2.Text, TextBox3.Text, DropDownList3.SelectedValue, TextBox5.Text,imgByte, TextBox7.Text);
                    Label1.Text = "Added Successfully";
                }
                TextBox8.Text = string.Empty;
                TextBox2.Text = string.Empty;
                TextBox3.Text = string.Empty;               
                TextBox5.Text = string.Empty;                
                TextBox7.Text = string.Empty;
            }
            

        }
        
        
       
    }
}