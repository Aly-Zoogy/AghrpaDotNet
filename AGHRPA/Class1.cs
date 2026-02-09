using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace AGHRPA
{
   
    public class Class1
    {
       // public SqlConnection cn = new SqlConnection("Data Source=41.39.56.50;Initial Catalog=aghrpa32;Integrated Security=True");
 //    public SqlConnection cn = new SqlConnection("Data Source=dc;Initial Catalog=Aghreba_Gharb;Persist Security Info=True;User ID=net;Password=NETwork2000");
   //   public SqlConnection cn = new SqlConnection("Data Source=dc;Initial Catalog=Aghreba_Shark;Persist Security Info=True;User ID=net;Password=NETwork2000");
            public SqlConnection cn = new SqlConnection("Data Source=dc;Initial Catalog=aghrpa;Persist Security Info=True;User ID=net;Password=NETwork2000");

        public Class1()
        {

            try
            {
                cn.Open();
            }
            catch
            {
                HttpContext.Current.Response.Redirect("NoConnection.aspx", true);
              
            }
            
        }
        public void closecon()
        {
            cn.Close();
        }
        public void Add_Cust(string nam, string plac, string adrs,string phon,string phon2,int qunt,string ghrp,string ghrpt ,DateTime dat_hgz,DateTime tim_hgz,int kind,string num)
        {
            if (cn.State == ConnectionState.Closed)
            { cn.Open(); }
            SqlCommand cmd = new SqlCommand("Add_Cust", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nam", nam);
            cmd.Parameters.AddWithValue("@plac", plac);
            cmd.Parameters.AddWithValue("@adrs", adrs);
            cmd.Parameters.AddWithValue("@phon",phon);
            cmd.Parameters.AddWithValue("@phon2", phon2);
            cmd.Parameters.AddWithValue("@qunt", qunt);
            cmd.Parameters.AddWithValue("@ghrp", ghrp);
            cmd.Parameters.AddWithValue("@ghrpt", ghrpt);
            cmd.Parameters.AddWithValue("@dat_hgz", dat_hgz);
            cmd.Parameters.AddWithValue("@tim_hgz", tim_hgz);
            cmd.Parameters.AddWithValue("@kind", kind);
            cmd.Parameters.AddWithValue("@num", num);
            cmd.ExecuteNonQuery();
            cn.Close();
        }
        public void AddEsaldeleted(int IdKzna, int id, int IdOp, string dat, string tim, string UserName, string SrfCase, string NkCase, int CatId, int SecId, string Cat, decimal MtrPrice, decimal Qunt, decimal total, string kindpaystring, int kindpaynum, string ordernum, string datconvert, string bankname, string MorgaUser,DateTime DeletingDate,DateTime DeletingTime)
        {

            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();

            }
            SqlCommand cmd = new SqlCommand("Esaldeletedst", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdKzna", IdKzna);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@IdOp", IdOp);
            cmd.Parameters.AddWithValue("@dat", dat);
            cmd.Parameters.AddWithValue("@tim", tim);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@SrfCase", SrfCase);
            cmd.Parameters.AddWithValue("@NkCase", NkCase);
            cmd.Parameters.AddWithValue("@CatId", CatId);
            cmd.Parameters.AddWithValue("@SecId", SecId);
            cmd.Parameters.AddWithValue("@Cat", Cat);
            cmd.Parameters.AddWithValue("@MtrPrice", MtrPrice);
            cmd.Parameters.AddWithValue("@Qunt", Qunt);
            cmd.Parameters.AddWithValue("@total", total);
            cmd.Parameters.AddWithValue("@kindpaystring", kindpaystring);
            cmd.Parameters.AddWithValue("@kindpaynum", kindpaynum);
            cmd.Parameters.AddWithValue("@ordernum", ordernum);
            cmd.Parameters.AddWithValue("@datconvert", datconvert);
            cmd.Parameters.AddWithValue("@bankname", bankname);
            cmd.Parameters.AddWithValue("@MorgaUser", MorgaUser);
            cmd.Parameters.AddWithValue("@DeletingDate", DeletingDate);
            cmd.Parameters.AddWithValue("@DeletingTime", DeletingTime);
            cmd.ExecuteNonQuery();
            cn.Close();
        }

        public void Add_cart(int newid,int crt_id, string nam,string k_id, string plac, string adrs, string phon1, string phon2, int qunt,int num,string dat_esh, string n_esal,string nmc_elec,string stat,string user_nam,int CenyerId,string file_no,int distn)
        {
          
            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();

            }
            SqlCommand cmd = new SqlCommand("Add_cart2", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@newid", newid);
            cmd.Parameters.AddWithValue("@krt_id", crt_id);
            cmd.Parameters.AddWithValue("@nam", nam);
            cmd.Parameters.AddWithValue("@k_id", k_id);
            cmd.Parameters.AddWithValue("@plac", plac);
            cmd.Parameters.AddWithValue("@adrs", adrs);
            cmd.Parameters.AddWithValue("@phon1", phon1);
            cmd.Parameters.AddWithValue("@phon2", phon2);
            cmd.Parameters.AddWithValue("@qunt", qunt);
            cmd.Parameters.AddWithValue("@num", num);           
            cmd.Parameters.AddWithValue("@dat_esh", dat_esh);
            cmd.Parameters.AddWithValue("@n_esal", n_esal);
            cmd.Parameters.AddWithValue("@nmc_elec", nmc_elec);
            cmd.Parameters.AddWithValue("@stat",stat );
            cmd.Parameters.AddWithValue("@user_nam", user_nam);
            cmd.Parameters.AddWithValue("@CenterId", CenyerId);
            cmd.Parameters.AddWithValue("@file_no", file_no);
            cmd.Parameters.AddWithValue("@distn", distn);


            cmd.ExecuteNonQuery();
            cn.Close();
        }
        public void AddCartsUpdated(int newid, int crt_id, string nam, string k_id, string plac, string adrs, string phon1, string phon2, int qunt, int num, string dat_esh, string n_esal, string nmc_elec, string stat, Boolean allow, string UserUpdate,DateTime DateUpdate,DateTime TimeUpdate)
        {

            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();

            }
            SqlCommand cmd = new SqlCommand("AddCartsUpdated", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@newid", newid);
            cmd.Parameters.AddWithValue("@krt_id", crt_id);
            cmd.Parameters.AddWithValue("@nam", nam);
            cmd.Parameters.AddWithValue("@k_id", k_id);
            cmd.Parameters.AddWithValue("@plac", plac);
            cmd.Parameters.AddWithValue("@adrs", adrs);
            cmd.Parameters.AddWithValue("@phon1", phon1);
            cmd.Parameters.AddWithValue("@phon2", phon2);
            cmd.Parameters.AddWithValue("@qunt", qunt);
            cmd.Parameters.AddWithValue("@num", num);
            cmd.Parameters.AddWithValue("@dat_esh", dat_esh);
            cmd.Parameters.AddWithValue("@n_esal", n_esal);
            cmd.Parameters.AddWithValue("@nmc_elec", nmc_elec);
            cmd.Parameters.AddWithValue("@stat", stat);
            cmd.Parameters.AddWithValue("@allow", allow);
            cmd.Parameters.AddWithValue("@UserUpdate", UserUpdate);
            cmd.Parameters.AddWithValue("@DateUpdate", DateUpdate);
            cmd.Parameters.AddWithValue("@TimeUpdate", TimeUpdate);
            cmd.ExecuteNonQuery();
            cn.Close();
        }
        public void Add_ksyma(int id, string nam, string num_tw, int knd_tw, Single watrk, int watrg, Single shpk, int shpg, Single drypak, int drypag, decimal nklk, int nklg, Single frokk, int frokg, Single othrk, int othrg, decimal sm, DateTime dat, string prv,string totalstring,int qunt)
        {

            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();

            }
            SqlCommand cmd = new SqlCommand("Add_ksyma3", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nam", nam);
            cmd.Parameters.AddWithValue("@num_tw", num_tw );
            cmd.Parameters.AddWithValue("@knd_tw", knd_tw);
            cmd.Parameters.AddWithValue("@watrk", watrk );
            cmd.Parameters.AddWithValue("@shpk", shpk);
            cmd.Parameters.AddWithValue("@shpg", shpg);
            cmd.Parameters.AddWithValue("@watrg", watrg);
            cmd.Parameters.AddWithValue("@drypak", drypak);
            cmd.Parameters.AddWithValue("@drypag", drypag );
            cmd.Parameters.AddWithValue("@nklk", nklk);
            cmd.Parameters.AddWithValue("@nklg", nklg);
            cmd.Parameters.AddWithValue("@frokk", frokk);
            cmd.Parameters.AddWithValue("@frokg", frokg);
            cmd.Parameters.AddWithValue("@othrk", othrk);
            cmd.Parameters.AddWithValue("@othrg", othrg);
            cmd.Parameters.AddWithValue("@sm", sm);
            cmd.Parameters.AddWithValue("@dat", dat);
            cmd.Parameters.AddWithValue("@prv", prv);
            cmd.Parameters.AddWithValue("@totalstring", totalstring);
            cmd.Parameters.AddWithValue("@qunt", qunt);
            cmd.ExecuteNonQuery();
            cn.Close();
        }

        public void edtcart(string k_id, string plac, string adrs, string phon1, string phon2, int qunt, int num, string n_esal, string nmc_elec, string stat, int newid,Boolean allow)
        {

            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();

            }
            SqlCommand cmd = new SqlCommand("edtcrt", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@nam", nam);
            cmd.Parameters.AddWithValue("@k_id", k_id);
            cmd.Parameters.AddWithValue("@plac", plac);
            cmd.Parameters.AddWithValue("@adrs", adrs);
            cmd.Parameters.AddWithValue("@phon1", phon1);
            cmd.Parameters.AddWithValue("@phon2", phon2);
            cmd.Parameters.AddWithValue("@qunt", qunt);
            cmd.Parameters.AddWithValue("@num", num);
            //cmd.Parameters.AddWithValue("@dat_esh", dat_esh);
            cmd.Parameters.AddWithValue("@n_esal", n_esal);
            cmd.Parameters.AddWithValue("@nmc_elec", nmc_elec);
            cmd.Parameters.AddWithValue("@stat", stat);
            cmd.Parameters.AddWithValue("@newid", newid);
            cmd.Parameters.AddWithValue("@allow", allow);
            cmd.ExecuteNonQuery();
            cn.Close();
        }

        public void Add_driver_car(string nam, string car_num)
        {
            if (cn.State == ConnectionState.Closed)
            { cn.Open(); }
            SqlCommand cmd = new SqlCommand("Add_driver_car", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nam", nam);
            cmd.Parameters.AddWithValue("@car_num", car_num);
            cmd.ExecuteNonQuery();
            cn.Close();
        }

        public void DeletCopons(int IdKzna,int IdOp,int id,int qunt)
        {

            if (cn.State == ConnectionState.Closed)
            {
                cn.Open();

            }
            SqlCommand cmd = new SqlCommand("DeletCopons", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IdKzna", IdKzna);
            cmd.Parameters.AddWithValue("@IdOp", IdOp);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@qunt", qunt);
            cmd.ExecuteNonQuery();
            cn.Close();
        }

        /*  public object knd_tw { get; set; }

          internal void Add_ksyma(string p, string n, int k, object p_2, object p_3, object p_4, object p_5, object p_6, object p_7, object p_8, object p_9)
          {
              throw new NotImplementedException();
          }

          internal void edtcart(string p, string p_2, string p_3, string p_4, string p_5, string p_6, int p_7, int p_8, string p_9, string p_10, string p_11)
          {
              throw new NotImplementedException();
          }*/
    }
}