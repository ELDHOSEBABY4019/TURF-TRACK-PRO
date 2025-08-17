using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class categoryshow : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mainclass cls1 = new mainclass();
                Repeater1.DataSource = cls1.getcategory1();
                Repeater1.DataBind();               
            }

            
        }
        protected void cat_edit_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string cdata = bt.CommandName;
            Response.Redirect("categoryedit.aspx?command=" + cdata);
        }
        protected void btn_view_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;
            string cdata = bt.CommandName;
            Response.Redirect("viewselectedturf.aspx?command=" + cdata);
        }
        protected void cat_delete_Click(object sender, EventArgs e)
        {
            Button bt = new Button();
            bt = (Button)sender;

            mainclass cls = new mainclass();
            DataTable Dt = new DataTable();
            Dt = cls.removecategory(bt.CommandName);

            mainclass cls2 = new mainclass();
            DataTable Dt2 = new DataTable();
            Dt2 = cls2.removecatandturf(bt.CommandName);

            mainclass cls1 = new mainclass();
            Repeater1.DataSource = cls1.getcategory();
            Repeater1.DataBind();           

        }

    }
}