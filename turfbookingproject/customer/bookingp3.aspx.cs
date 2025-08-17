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
    public partial class bookingp3 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["session"] == null)
            {
                Response.Redirect("error403.aspx");
            }
            else
            {
                if (!IsPostBack)
                {
                    RangeValidator1.MinimumValue = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
                    RangeValidator1.MaximumValue = DateTime.Now.AddDays(10).ToString("yyyy-MM-dd");

                    //mainclass m1 = new mainclass();
                    //DropDownList1.DataSource = m1.getbookingtime();
                    //DropDownList1.DataTextField = "timeshow";
                    //DropDownList1.DataValueField = "timeid";
                    //DropDownList1.DataBind();

                    mainclass m = new mainclass();
                    String str = Request.QueryString["command"].ToString();

                    Label7.Text = str;

                    DataTable Dt = new DataTable();
                    Dt = m.viewspecificturf(str);
                    if (Dt.Rows.Count > 0)
                    {
                        Image2.ImageUrl = "data:image/png;base64," + Convert.ToBase64String((byte[])Dt.Rows[0]["dimage"], 0, ((byte[])Dt.Rows[0]["dimage"]).Length);
                        Label9.Text = Dt.Rows[0]["turfname"].ToString();
                        Label10.Text = Dt.Rows[0]["districtname"].ToString();
                        Label11.Text = Dt.Rows[0]["placename"].ToString();
                        Label12.Text = Dt.Rows[0]["categoryname"].ToString();
                        Label13.Text = Dt.Rows[0]["price"].ToString();
                        //Label14.Text = Dt.Rows[0]["wtime"].ToString();
                        Label15.Text = Dt.Rows[0]["pincode"].ToString();
                    }

                    Label8.Text = (string)Session["session"];
                    Label16.Text = string.Empty;
                    Label1.Text = string.Empty;
                }
            }     
        }       

        protected void Button1_Click(object sender, EventArgs e)
        {
            
            
            mainclass m2 = new mainclass();
            DataTable Dt = new DataTable();

            string currentdate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            /*Convert.ToString(DateTime.Today);*/       

            Dt =m2.alreadybookedornot(TextBox1.Text,DropDownList1.SelectedValue,Label15.Text);

            if (DropDownList1.SelectedIndex == 0)
            {
                Label1.Text = "*select a time Slot";
            }
            else if(Dt.Rows.Count>0)
            {
                Label16.Text = "*This slot is already booked";
            } 
            else if(DropDownList1.SelectedValue=="")
            {
                Label16.Text = "*Select a time slot";
            }
            
            else
            {              

                Session["p1"] = currentdate;
                Session["p2"] = TextBox1.Text;
                Session["p3"] = Label7.Text;
                Session["p4"] = Label8.Text;

                Session["p5"] = DropDownList1.SelectedValue;
                Session["p6"] = Label13.Text;
                Session["p7"] = Label11.Text;
                Session["p8"] = Label15.Text;
                Response.Redirect("paymentpage.aspx");
                Label16.Text = DropDownList1.SelectedValue;
            }            
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            
                mainclass m1 = new mainclass();
                DropDownList1.DataSource = m1.getbookingtime(TextBox1.Text);
                DropDownList1.DataTextField = "timeshow";
                DropDownList1.DataValueField = "timeid";
                DropDownList1.DataBind();
            
            
        }
    }
}