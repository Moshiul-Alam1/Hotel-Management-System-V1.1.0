using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_2__amah_
{
    internal class Function
    {


        // ========================================= 1. method for to connect to the sql server (if you have sql server )============
        //public SqlConnection getConnection()
        //{
        //    string conStr = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HotelDBAmah;Integrated Security=True";
        //    SqlConnection con = new SqlConnection();
        //    //con.ConnectionString = @"data source = (localdb)\\MSSQLLocalDB;database=HotelDB1;integrated security = True";
        //    con.ConnectionString = conStr;
        //    try
        //    {
        //        //con.Open();
        //        //MessageBox.Show("Connected");
        //        //con.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }

        //    return con;
        //}
        //======================================================== end ====================================================



        // ==== inbuild database ======================================= in bulild mdf and idf file ============================
        //public SqlConnection getConnection()
        //{
        //    string dbPath = Path.Combine(
        //        Application.StartupPath,
        //        "Database",
        //        "HotelDBAmah.mdf"
        //    );

        //    // good 
        //    //string conStr =
        //    //    $@"Data Source=(LocalDB)\MSSQLLocalDB;
        //    //AttachDbFilename={dbPath};
        //    //Integrated Security=True;";


        //    // best 
        //    string conStr =
        //    $@"Data Source=(LocalDB)\MSSQLLocalDB;
        //    AttachDbFilename={dbPath};
        //    Integrated Security=True;
        //    MultipleActiveResultSets=True";

        //    return new SqlConnection(conStr);
        //}



        // error read only database error fix 
        public SqlConnection getConnection()
        {
            // ১. উইন্ডোজের Common Application Data (C:\ProgramData) ফোল্ডারের পাথ নেওয়া
            string programDataPath = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);

            // ২. এই ফোল্ডারের ভেতরে আপনার অ্যাপের নামে একটি সাব-ফোল্ডার তৈরি করা
            string appFolder = Path.Combine(programDataPath, "Hotel_2_amah");
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }

            // ৩. টার্গেট ডাটাবেজ ফাইল পাথ (যেখান থেকে ডাটা রিড/রাইট হবে)
            string targetDbPath = Path.Combine(appFolder, "HotelDBAmah.mdf");

            // ৪. সোর্স ডাটাবেজ ফাইল পাথ (যা ইনো সেটআপ দিয়ে Program Files-এ ইনস্টল হয়েছে)
            string sourceDbPath = Path.Combine(Application.StartupPath, "Database", "HotelDBAmah.mdf");

            // ৫. যদি টার্গেট ফোল্ডারে ডাটাবেজ না থাকে, তবে প্রথমবার চালুর সময় এটি কপি হবে
            if (!File.Exists(targetDbPath))
            {
                if (File.Exists(sourceDbPath))
                {
                    File.Copy(sourceDbPath, targetDbPath);
                }
                else
                {
                    MessageBox.Show("Database template file not found in installation folder!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // 🎯 আপনার নতুন কানেকশন স্ট্রিং (যা ProgramData-র ফাইলটিকে পয়েন্ট করছে)
            string conStr = $@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename={targetDbPath};Integrated Security=True;MultipleActiveResultSets=True;";

            return new SqlConnection(conStr);
        }



        //================================================= End =======================================================



        // 2. getData method: retrieves data from the database (for SELECT queries) // to get data to show on the app .
        public DataSet getData(String query)
        {
            SqlConnection con = getConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandText = query;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        // 3. setData method: executes INSERT/UPDATE/DELETE queries
        public void setData(String query, String message)
        {
            SqlConnection con = getConnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            con.Open();
            cmd.CommandText = query;
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("" + message + "", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


    }
}
