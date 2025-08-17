using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class turfshowdetails : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {               
                getdata();
            }
        }     

        protected void btn_view_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string tdata = bt.CommandName;
            Response.Redirect("viewselectedturf.aspx?command=" + tdata);
        }

        /*protected void btn_edit_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt=(Button)sender;
            string tdata = bt.CommandName;
            Response.Redirect("editturf.aspx?command=" + tdata);        }*/

        protected void btn_delete_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            mainclass cls = new mainclass();
            DataTable Dt = new DataTable();
            Dt = cls.removeturf(bt.CommandName);
            getdata();
        }
        public void getdata()
        {
            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.getturfdata();
            Repeater1.DataBind();
        }

        
    }
}