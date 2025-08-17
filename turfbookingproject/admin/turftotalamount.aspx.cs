using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class turftotalamount : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                mainclass cls = new mainclass();
                DataTable dt = new DataTable();
                Repeater1.DataSource = cls.totalamountforeachturf();
                Repeater1.DataBind();

                DataTable dt2 = new DataTable();
                dt2 = cls.totalamount();
                if (dt2.Rows.Count > 0)
                {
                    Label1.Text = dt2.Rows[0]["total_amount"].ToString();
                }
            }
        }
    }
}