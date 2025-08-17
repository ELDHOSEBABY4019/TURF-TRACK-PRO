using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class viewselectedturf : System.Web.UI.Page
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
            /*string tdata = Request.QueryString["command"];
            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.viewselectedturf(tdata);
            Repeater1.DataBind();*/

            mainclass m = new mainclass();
            String str = Request.QueryString["command"].ToString();
            DataList1.DataSource = m.viewspecificturf(str);
            DataList1.DataBind();
        }
        protected void btn_edit_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string tdata = bt.CommandName;
            Response.Redirect("editturf.aspx?command=" + tdata);
        }

        protected void btn_addcat_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string tdata = bt.CommandName;
            Response.Redirect("turfaddcat.aspx?command=" + tdata);
        }

        protected void btn_changecat_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string tdata = bt.CommandName;
            Response.Redirect("changecat.aspx?command=" + tdata);
        }
    }
}