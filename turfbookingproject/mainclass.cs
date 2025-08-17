using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Xml.Resolvers;
using turfbookingproject.admin;

namespace turfbookingproject
{
    public class mainclass : dbcon
    {
        //admin login page
        internal DataTable adminlogin(string adminid, string adminpass)
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adpt = new SqlDataAdapter("select * from admintable where adminid=@adminid and adminpassword=@adminpass", sqlcom);

            adpt.SelectCommand.Parameters.AddWithValue("@adminid", adminid);
            adpt.SelectCommand.Parameters.AddWithValue("@adminpass", adminpass);
            
            adpt.Fill(dt);
            return dt;
        }

        //admin dashboard page
        internal DataTable turfcount()
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adpt = new SqlDataAdapter("select count(distinct pincode) as turfcount from turfaddingtable17", sqlcom);

            //adpt.SelectCommand.Parameters.AddWithValue("@adminid", adminid);
            //adpt.SelectCommand.Parameters.AddWithValue("@adminpass", adminpass);

            adpt.Fill(dt);
            return dt;
        }

        internal DataTable custcount()
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adpt = new SqlDataAdapter("select count(distinct custid) as custcount from custregistable17", sqlcom);           

            adpt.Fill(dt);
            return dt;
        }
        internal DataTable bookingcount()
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adpt = new SqlDataAdapter("select count(bid) as bookingcount from bookingtable17 where status!=2", sqlcom);

            adpt.Fill(dt);
            return dt;
        }

        internal DataTable feedbackcount()
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adpt = new SqlDataAdapter("select count(feedbackid) as feedbackcount from feedbacktable17", sqlcom);

            adpt.Fill(dt);
            return dt;
        }

        internal DataTable amounttotal()
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adpt = new SqlDataAdapter("select sum(rate) as totalamount from bookingtable17 where status!=2", sqlcom);

            adpt.Fill(dt);
            return dt;
        }
        internal DataTable cancelcount()
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            DataTable dt = new DataTable();
            adpt = new SqlDataAdapter("select count(bid) as cancelcount from bookingtable17 where status=2", sqlcom);

            adpt.Fill(dt);
            return dt;
        }


        //district adding page functions
        internal void insertdistrict(string disname)
        {
            SqlCommand cmd = new SqlCommand("insert into districttable17(districtname)values(@name)", sqlcom);
            cmd.Parameters.AddWithValue("@name", disname);
            cmd.ExecuteNonQuery();
        }
        internal DataTable getdistrict()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from districttable17", sqlcom);
            adpt.Fill(dt);           

            dt.Rows.InsertAt(dt.NewRow(), 0);
            dt.Rows[0]["districtid"] = 0;
            dt.Rows[0]["districtname"] = "-----------Select-----------";
            return dt;
        }
        internal DataTable getdistrict1()//admin page view
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from districttable17", sqlcom);
            adpt.Fill(dt);            
            return dt;
        }

        //category adding page functions
        internal void insertcategory(string catename)
        {
            SqlCommand cmd = new SqlCommand("insert into categorytable17(categoryname,status)values(@name,1)", sqlcom);
            cmd.Parameters.AddWithValue("@name", catename);
           
            cmd.ExecuteNonQuery();
        }


        //category view page functions

        internal DataTable getcategory()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from categorytable17 where status=1", sqlcom);
            adpt.Fill(dt);

            dt.Rows.InsertAt(dt.NewRow(), 0);
            dt.Rows[0]["categoryid"] = 0;
            dt.Rows[0]["categoryname"] = "-----------Select-----------";
            return dt;            
        }
        internal DataTable getcategory1()//admin page view
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from categorytable17 where status=1", sqlcom);
            adpt.Fill(dt);            
            return dt;
        }
        internal DataTable getcategory(string id)//function in repeater of category
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from categorytable17 where categoryid=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", id);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable removecategory(string id)//function in repeater of category
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("update categorytable17 set status=2 where categoryid=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", id);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable removecatandturf(string id)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("update turfaddingtable17 set status=2 where category=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", id);
            adpt.Fill(dt);
            return dt;
        }
        //category editing page functions
        internal DataTable viewcategorydetails(string id)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from categorytable17 where categoryid=@id", sqlcom);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter adt = new SqlDataAdapter(cmd);
            adt.Fill(dt);
            return dt;
        }
        internal void updatecategory(string name, byte[] imgbyte, string id)
        {
            SqlCommand cmd = new SqlCommand("update categorytable17 set categoryname=@catname,cimage=@image where categoryid=@id", sqlcom);
            //SqlCommand cmd2 = new SqlCommand("update turfaddingtable17 set category=@catname where category=@id", sqlcom);
            
            cmd.Parameters.AddWithValue("@catname", name);
            cmd.Parameters.AddWithValue("@image", imgbyte);
            cmd.Parameters.AddWithValue("@id", id);                        
            cmd.ExecuteNonQuery();

            //cmd2.Parameters.AddWithValue("@catname", name);
            //cmd2.Parameters.AddWithValue("@id", id);
            //cmd2.ExecuteNonQuery();
        }
        internal void updatecategory(string name, string id)
        {
            SqlCommand cmd = new SqlCommand("update categorytable17 set categoryname=@catname where categoryid=@id", sqlcom);
            //SqlCommand cmd2 = new SqlCommand("update turfaddingtable17 set category=@catname where category=@id", sqlcom);

            cmd.Parameters.AddWithValue("@catname", name);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();

            //cmd2.Parameters.AddWithValue("@catname", name);
            //cmd2.Parameters.AddWithValue("@id", id);
            //cmd2.ExecuteNonQuery();
        }

        //Time Adding page function
        internal void inserttime(string timeshow)
        {
            SqlCommand cmd = new SqlCommand("insert into timeaddingtable17(timeshow)values(@timeshow)", sqlcom);
            cmd.Parameters.AddWithValue("@timeshow", timeshow);
            cmd.ExecuteNonQuery();
        }
        internal DataTable gettime()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from timeaddingtable17", sqlcom);
            adpt.Fill(dt);
            return dt;
        }

        //Turf Name adding page function
        internal void insertturfname(string turfname)
        {
            SqlCommand cmd = new SqlCommand("insert into turfnametable17(tname,status)values(@turfname,1)", sqlcom);
            cmd.Parameters.AddWithValue("@turfname", turfname);
            cmd.ExecuteNonQuery();
        }
                
        //Turf Adding page functions
        internal void insertturf(string turfname, string distr, string pname, string pinc, string category, string rate, byte[] imgByte, string phnum)
        {
            SqlCommand cmd = new SqlCommand("insert into turfaddingtable17(turfname,district,placename,pincode,category,price,dimage,phno,status)values(@tname,@district,@pname,@pincode,@categ,@rate,@imgbyte,@phnum,1)", sqlcom);
            cmd.Parameters.AddWithValue("@tname", turfname);

            cmd.Parameters.AddWithValue("@district", distr);
            cmd.Parameters.AddWithValue("@pname", pname);
            cmd.Parameters.AddWithValue("@pincode", pinc);

            cmd.Parameters.AddWithValue("@categ", category);
            
            cmd.Parameters.AddWithValue("@rate", rate);
            //cmd.Parameters.AddWithValue("@wtime", wtime);
            cmd.Parameters.AddWithValue("@imgbyte", imgByte);

            cmd.Parameters.AddWithValue("@phnum", phnum);

            cmd.ExecuteNonQuery();
            sqlcom.Close();
        }
        

        internal DataTable getturfdata()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from turfaddingtable17,districttable17,categorytable17 where turfaddingtable17.district=districttable17.districtid and turfaddingtable17.category=categorytable17.categoryid and turfaddingtable17.status=1", sqlcom);
            adpt.Fill(dt);
            return dt;
        }
        //viewing turf page functions

        internal DataTable viewselectedturf(string id)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adt = new SqlDataAdapter("select * from turfaddingtable17 where turfid=@id", sqlcom);
            adt.SelectCommand.Parameters.AddWithValue("@id", id);
            adt.Fill(dt);
            return dt;
        }
        internal DataTable removeturf(string id)//repeater function of turf page
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("update turfaddingtable17 set status=2 where @id=turfid", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", id);
            adpt.Fill(dt);
            return dt;
        }
        //multiple category adding page
        internal DataTable viewdturfdetails1(string id)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from districttable17,turfaddingtable17 where turfaddingtable17.district=districttable17.districtid and status=1 and turfid=@id", sqlcom);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter adt = new SqlDataAdapter(cmd);
            adt.Fill(dt);
            return dt;
        }


        //Turf editing page
        internal DataTable viewdturfdetails(string id)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from turfaddingtable17,categorytable17,districttable17 where turfaddingtable17.district=districttable17.districtid and turfaddingtable17.category=categorytable17.categoryid and turfaddingtable17.status=1 and turfid=@id", sqlcom);
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter adt = new SqlDataAdapter(cmd);
            adt.Fill(dt);
            return dt;
        }
        internal void updateturfimg(string turfname, string distr, string pname, string pinc,string rate,byte[] imgByte, string phnum, string id,string pin2)
        {
            SqlCommand cmd = new SqlCommand("update turfaddingtable17 set turfname=@tname,district=@district,placename=@pname,pincode=@pincode,sqft=@sqfeet,price=@rate,dimage=@imgbyte,phno=@phnum where pincode=@pin2", sqlcom);
            cmd.Parameters.AddWithValue("@tname", turfname);

            cmd.Parameters.AddWithValue("@district", distr);
            cmd.Parameters.AddWithValue("@pname", pname);
            cmd.Parameters.AddWithValue("@pincode", pinc);

            //cmd.Parameters.AddWithValue("@categ", category);
            
            cmd.Parameters.AddWithValue("@rate", rate);
            //cmd.Parameters.AddWithValue("@wtime", wtime);
            cmd.Parameters.AddWithValue("@imgbyte", imgByte);

            cmd.Parameters.AddWithValue("@phnum", phnum);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.Parameters.AddWithValue("@pin2", pin2);

            cmd.ExecuteNonQuery();
            sqlcom.Close();
        }
        internal void updateturfdata(string turfname, string distr, string pname, string pinc, string rate, string phnum, string id,string pin2)
        {
            SqlCommand cmd = new SqlCommand("update turfaddingtable17 set turfname=@tname,district=@district,placename=@pname,pincode=@pincode,price=@rate,phno=@phnum where pincode=@pin2", sqlcom);

            cmd.Parameters.AddWithValue("@tname", turfname);

            cmd.Parameters.AddWithValue("@district", distr);
            cmd.Parameters.AddWithValue("@pname", pname);
            cmd.Parameters.AddWithValue("@pincode", pinc);

            //cmd.Parameters.AddWithValue("@categ", category);           
            cmd.Parameters.AddWithValue("@rate", rate);
            //cmd.Parameters.AddWithValue("@wtime", wtime);


            cmd.Parameters.AddWithValue("@phnum", phnum);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.Parameters.AddWithValue("@pin2", pin2);

            cmd.ExecuteNonQuery();
            sqlcom.Close();
        }
        //date wise report for admin
        internal DataTable datewisebookreport(string fdate,string tdate)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and gamedate<=@tdate and gamedate>=@fdate and bookingtable17.status!=2 order by bid", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@tdate", tdate);
            adpt.SelectCommand.Parameters.AddWithValue("@fdate", fdate);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable datewisebookreportno(string fdate, string tdate)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select count(*) as nob from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and gamedate<=@tdate and gamedate>=@fdate and bookingtable17.status!=2", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@tdate", tdate);
            adpt.SelectCommand.Parameters.AddWithValue("@fdate", fdate);
            adpt.Fill(dt);
            return dt;
        }

        //date wise cancel report for admin
        internal DataTable datewisecancelreport(string fdate, string tdate)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and canceldate<=@tdate and canceldate>=@fdate and bookingtable17.status=2", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@tdate", tdate);
            adpt.SelectCommand.Parameters.AddWithValue("@fdate", fdate);
            adpt.Fill(dt);
            return dt;
        }
        //customer report page
        internal DataTable bookinghistory()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17,custregistable17 where bookingtable17.custid=custregistable17.custid and bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and bookingtable17.status!=2 order by bid", sqlcom);
            
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable bookinghistorybill(string str)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17,custregistable17 where bookingtable17.custid=custregistable17.custid and bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and bid=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", str);
            adpt.Fill(dt);           
            return dt;
        }
        internal DataTable bookinghistoryno()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select count(*) as nob from bookingtable17,turfaddingtable17,timeaddingtable17,custregistable17 where bookingtable17.custid=custregistable17.custid and bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and bookingtable17.status!=2", sqlcom);

            adpt.Fill(dt);
            return dt;
        }
        internal DataTable cancelhistory()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and bookingtable17.status=2", sqlcom);
            adpt.Fill(dt);
            return dt;
        }

        //customer registration page
        internal void insertcustdt(string uname, string mail, string pass,string phnum)
        {
            SqlCommand cmd = new SqlCommand("insert into custregistable17(username,mailid,password,phonenum)values(@uname,@mail,@pass,@phnum)", sqlcom);
            cmd.Parameters.AddWithValue("@uname", uname);
            cmd.Parameters.AddWithValue("@mail", mail);
            cmd.Parameters.AddWithValue("@pass", pass);
            //cmd.Parameters.AddWithValue("@cpass", cpass);
           // cmd.Parameters.AddWithValue("@sex", sex);
            cmd.Parameters.AddWithValue("@phnum", phnum);
            cmd.ExecuteNonQuery();
            sqlcom.Close();
        }
        internal object getcustdetails()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from custregistable17", sqlcom);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable sameidupdate(string cid)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from custregistable17 where custid=@custid", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@custid", cid);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable checkmail(string mail)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from custregistable17 where mailid=@mailid", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@mailid", mail);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable username(string uname)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from custregistable17 where username=@uname", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@uname", uname);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable phonenum(string phnum)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from custregistable17 where phonenum=@phnum", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@phnum", phnum);
            adpt.Fill(dt);
            return dt;
        }

        //Customer Login Page
        internal DataTable custlogin(string email, string pass)
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            adpt = new SqlDataAdapter("select custid,mailid,password from custregistable17 where mailid=@email and password=@pass", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@email", email);
            adpt.SelectCommand.Parameters.AddWithValue("@pass", pass);
            DataTable dt = new DataTable();
            adpt.Fill(dt);
            return dt;
        }
        //data list page function page 2
        internal object datalistturfdata()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from turfaddingtable17 where status=1", sqlcom);
            //adpt.SelectCommand.Parameters.AddWithValue("@id", str);
            adpt.Fill(dt);
            return dt;
        }
        



        //select district booking page
        internal DataTable selectdistrict(string district)
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            adpt = new SqlDataAdapter("select districtid from districttable17 where districtid=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", district);            
            DataTable dt = new DataTable();
            adpt.Fill(dt);
            return dt;
        }

        //select category booking page
        internal DataTable selectcategory(string category)
        {
            SqlDataAdapter adpt = new SqlDataAdapter();
            adpt = new SqlDataAdapter("select categoryid from categorytable17 where categoryid=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", category);
            DataTable dt = new DataTable();
            adpt.Fill(dt);
            return dt;
        }
        //booking datalist p2
        internal DataTable getturfdata(string did,string cid)
        {
            DataTable Dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from turfaddingtable17,districttable17,categorytable17 where turfaddingtable17.district=districttable17.districtid and turfaddingtable17.category=categorytable17.categoryid and district=@did and category=@cid and turfaddingtable17.status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@did", did);
            adpt.SelectCommand.Parameters.AddWithValue("@cid", cid);
            adpt.Fill(Dt);
            return Dt;
        }
        //booking datalist p3
        internal DataTable getbookingtime(string gamedate)
        {
            DataTable dt = new DataTable();
           // SqlDataAdapter adpt = new SqlDataAdapter("select * from timeaddingtable17 ORDER BY timeid", sqlcom);
            SqlDataAdapter adpt = new SqlDataAdapter("select * from timeaddingtable17 where timeid not in(select timeid from bookingtable17 where gamedate=@gamedate and status=1)", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@gamedate", gamedate);
            adpt.Fill(dt);

            dt.Rows.InsertAt(dt.NewRow(), 0);
            dt.Rows[0]["timeid"] = 0;
            dt.Rows[0]["timeshow"] = "-----------Select-----------";
            return dt;
            
        }

        internal void bookturf(string curdate,string gdate,string tid, string cid, string slot, string price,string location,string pincode)
        {
            SqlCommand cmd = new SqlCommand("insert into bookingtable17(currentdate,gamedate,custid,turfid,timeid,location,pincode,rate,status)values(@curdate,@gdate,@cid,@tid,@slot,@location,@pincode,@price,1)", sqlcom);

            cmd.Parameters.AddWithValue("@curdate", curdate);
            cmd.Parameters.AddWithValue("@gdate", gdate);
            cmd.Parameters.AddWithValue("@cid", cid);
            cmd.Parameters.AddWithValue("@tid", tid);
            cmd.Parameters.AddWithValue("@slot", slot);
            cmd.Parameters.AddWithValue("@location", location);
            cmd.Parameters.AddWithValue("@pincode", pincode);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.ExecuteNonQuery();
        }

        internal DataTable viewspecificturf(string str)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from turfaddingtable17,districttable17,categorytable17 where turfaddingtable17.district=districttable17.districtid and turfaddingtable17.category=categorytable17.categoryid and turfid=@id", sqlcom);
            //SqlDataAdapter adpt = new SqlDataAdapter("select * from turfaddingtable17,districttable17,categorytable17 where turfaddingtable17.district=districttable17.districtid and turfaddingtable17.category=categorytable17.categoryid and turfaddingtable17.status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", str);
            adpt.Fill(dt);
            return dt;
        }

        //already booked or not
        internal DataTable alreadybookedornot(string gdate, string timeslot, string pincode)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17 where gamedate=@gdate and timeid=@timeslot and pincode=@pincode and status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@gdate", gdate);
            adpt.SelectCommand.Parameters.AddWithValue("@timeslot", timeslot);
            adpt.SelectCommand.Parameters.AddWithValue("@pincode", pincode);
            adpt.Fill(dt);
            return dt;
        }

        //booking history of a customer
        internal DataTable bookinghistory1(string cust)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and custid=@cust and bookingtable17.status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@cust", cust);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable bookinghistory2(string cust,string currentdate)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and gamedate>@currentdate and bookingtable17.turfid=turfaddingtable17.turfid and custid=@cust and bookingtable17.status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@cust", cust);
            adpt.SelectCommand.Parameters.AddWithValue("@currentdate", currentdate);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable bookinghistory3(string cust,string currentdate)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and gamedate<=@currentdate and custid=@cust and bookingtable17.status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@cust", cust);
            adpt.SelectCommand.Parameters.AddWithValue("@currentdate", currentdate);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable cancelhistory(string cust)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and custid=@cust and bookingtable17.status=2", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@cust", cust);
            adpt.Fill(dt);
            return dt;
        }
        //cancel booking by customer
        internal DataTable cancelbooking(string id,string canceldate)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("update bookingtable17 set status=2,canceldate=@canceldate where bid=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", id);
            adpt.SelectCommand.Parameters.AddWithValue("@canceldate", canceldate);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable paysuccess()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select max(bid) as  bid from bookingtable17 where bookingtable17.status=1", sqlcom);
            //adpt.SelectCommand.Parameters.AddWithValue("@turfid", turfid);
            adpt.Fill(dt);
            return dt;
        }

        internal void updatechangecat(string tdata, string changecat)
        {
            
            SqlCommand cmd = new SqlCommand("update turfaddingtable17 set category=@changecat where turfid=@tdata", sqlcom);

            cmd.Parameters.AddWithValue("@changecat", changecat);
            cmd.Parameters.AddWithValue("@tdata", tdata);

            cmd.ExecuteNonQuery();
            sqlcom.Close();


        }

        internal DataTable showbookingdetails(string bid,string cust)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,timeaddingtable17 where bookingtable17.timeid=timeaddingtable17.timeid and bookingtable17.turfid=turfaddingtable17.turfid and custid=@cust and bid=@bid and bookingtable17.status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@bid", bid);
            adpt.SelectCommand.Parameters.AddWithValue("@cust", cust);
            adpt.Fill(dt);
            return dt;
        }
        //profile viewing page
        internal DataTable viewprofile(string custid)
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("select * from custregistable17 where custid=@id", sqlcom);
            cmd.Parameters.AddWithValue("@id", custid);
            SqlDataAdapter adt = new SqlDataAdapter(cmd);
            adt.Fill(dt);
            return dt;
        }

        internal void updateprofile(string uname, string email, string mobile,string id)
        {
            SqlCommand cmd = new SqlCommand("update custregistable17 set username=@uname,mailid=@email,phonenum=@mobile where custid=@id", sqlcom);           

            cmd.Parameters.AddWithValue("@uname", uname);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@mobile", mobile);          
            cmd.Parameters.AddWithValue("@id", id);         

            cmd.ExecuteNonQuery();
            sqlcom.Close();
        }

        internal DataTable checkpassword(string id)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from custregistable17 where custid=@id", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@id", id);            
            adpt.Fill(dt);
            return dt;
        }

        internal void changepassword(string id,string pass)
        {
            SqlCommand cmd = new SqlCommand("update custregistable17 set password=@pass where custid=@id", sqlcom);
            cmd.Parameters.AddWithValue("@pass", pass);            
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            sqlcom.Close();
        }
        //this category exist for this turf
        internal DataTable alreadyexist(string tdata, string pin,string catsele)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from turfaddingtable17 where turfname=@name and category=@catsele and pincode=@pin and status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@name", tdata);
            adpt.SelectCommand.Parameters.AddWithValue("@pin", pin);
            adpt.SelectCommand.Parameters.AddWithValue("@catsele", catsele);
            adpt.Fill(dt);
            return dt;
        }
        //feedback for the booking turf
        internal DataTable feedbackbooking(string str)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17 where bid=@bid", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@bid", str);
            adpt.Fill(dt);
            return dt;
        }

        internal void feedbacksent(string bid, string custid, string feedback)
        {
            SqlCommand cmd = new SqlCommand("insert into feedbacktable17(feedback,bid,custid)values(@feedback,@bid,@custid)", sqlcom);

            SqlCommand cmd2 = new SqlCommand("update bookingtable17 set status=3 where bid=@bid", sqlcom);

            cmd.Parameters.AddWithValue("@feedback", feedback);
            cmd.Parameters.AddWithValue("@bid", bid);
            cmd.Parameters.AddWithValue("@custid", custid);
            cmd.ExecuteNonQuery();

            cmd2.Parameters.AddWithValue("@bid", bid);
            cmd2.ExecuteNonQuery();
        }

        internal DataTable viewfeedback()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from feedbacktable17,custregistable17 where feedbacktable17.custid=custregistable17.custid order by feedbackid", sqlcom);
            adpt.Fill(dt);
            return dt;
        }

        internal DataTable totalamountforeachturf()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("SELECT turfaddingtable17.turfname,bookingtable17.pincode,bookingtable17.location,SUM(bookingtable17.rate) as total_amount from custregistable17,turfaddingtable17,timeaddingtable17,bookingtable17 where custregistable17.custid=bookingtable17.custid and turfaddingtable17.turfid=bookingtable17.turfid and timeaddingtable17.timeid=bookingtable17.timeid and bookingtable17.status!=2 GROUP BY turfaddingtable17.turfname,bookingtable17.pincode,bookingtable17.location", sqlcom);
            //SqlDataAdapter adpt = new SqlDataAdapter("select location,pincode,sum(rate) as total_amount from bookingtable17 group by location,pincode", sqlcom);
            adpt.Fill(dt);
            return dt;
            //SELECT department, SUM(salary) AS total_salary FROM employees GROUP BY department;
        }

        internal DataTable alreadyexistingpincode(string pin)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from turfaddingtable17 where pincode=@pin and status=1", sqlcom);           
            adpt.SelectCommand.Parameters.AddWithValue("@pin", pin);            
            adpt.Fill(dt);
            return dt;
        }

        internal DataTable dailyreport(string date)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select * from bookingtable17,turfaddingtable17,custregistable17 where bookingtable17.turfid=turfaddingtable17.turfid and bookingtable17.custid=custregistable17.custid and currentdate=@date and bookingtable17.status!=2 and turfaddingtable17.status=1", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@date", date);
            adpt.Fill(dt);
            return dt;
        }

        internal DataTable dailyreportamount(string date)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select sum(rate) as total_amount from bookingtable17 where currentdate=@date and bookingtable17.status!=2", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@date", date);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable dailyreportnobook(string date)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select count(*) as nob from bookingtable17 where currentdate=@date and bookingtable17.status!=2", sqlcom);
            adpt.SelectCommand.Parameters.AddWithValue("@date", date);
            adpt.Fill(dt);
            return dt;
        }
        internal DataTable totalamount()
        {
            DataTable dt = new DataTable();
            SqlDataAdapter adpt = new SqlDataAdapter("select sum(rate) as total_amount from bookingtable17 where bookingtable17.status!=2", sqlcom);            
            adpt.Fill(dt);
            return dt;
        }



        //updatation
        internal DataTable maxcustreport(string fromdate, string todate)
        {
            DataTable dt = new DataTable();
            //SqlDataAdapter adpt = new SqlDataAdapter("select custregistable17.username,count(bookingtable17.custid) as cno from bookingtable17,custregistable17 join custregistable17 on bookingtable17.custid = custregistable17.custid where bookingtable17.custid=custregistable17.custid and currentdate<=@tdate and currentdate>=@fdate and bookingtable17.status!=2 group by bookingtable17.custid order by cno desc", sqlcom);

            SqlDataAdapter adpt = new SqlDataAdapter("select custregistable17.username, count(bookingtable17.custid) as cno from bookingtable17 join custregistable17 on bookingtable17.custid = custregistable17.custid where bookingtable17.currentdate <= @tdate and bookingtable17.currentdate >= @fdate and bookingtable17.status != 2 group by custregistable17.username order by cno desc",sqlcom);
            //SELECT custregistable17.customer_name, COUNT(bookingtable17.custid) AS cno FROM bookingtable17 JOIN custregistable17 ON bookingtable17.custid = custregistable17.custid WHERE bookingtable17.currentdate <= @tdate AND bookingtable17.currentdate >= @fdate AND bookingtable17.status != 2 group by custregistable17.customer_name ORDER BY cno desc
            adpt.SelectCommand.Parameters.AddWithValue("@tdate", todate);
            adpt.SelectCommand.Parameters.AddWithValue("@fdate", fromdate);
            adpt.Fill(dt);
            return dt;
        }
    }
}