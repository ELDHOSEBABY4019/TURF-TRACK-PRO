using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace turfbookingproject.admin
{
    public partial class districtadding : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.getdistrict1();
            Repeater1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            mainclass m1 = new mainclass();
            m1.insertdistrict(TextBox1.Text);

            mainclass cls = new mainclass();
            Repeater1.DataSource = cls.getdistrict1();
            Repeater1.DataBind();
        }
    }
}