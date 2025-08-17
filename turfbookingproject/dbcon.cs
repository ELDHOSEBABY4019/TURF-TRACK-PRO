using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace turfbookingproject
{
    public class dbcon
    {
        public SqlConnection sqlcom = new SqlConnection();
        public dbcon()
        {
            sqlcom = new SqlConnection(ConfigurationManager.AppSettings["con"].ToString());
            sqlcom.Open();
        }
    }
}