using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace ConsoleApp3
{
    internal class ConfigDemo
    {
       

        public void Shows()
        {
            
            string st = ConfigurationManager.ConnectionStrings["abc"].ConnectionString;

            using (SqlConnection con = new SqlConnection(st))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM contact", con);
               
                DataSet ds = new DataSet();
                da.Fill(ds, "c");

                DataTable dt = ds.Tables["c"];

                
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                   
                    for (int j = 0; j < dt.Columns.Count; j++)
                    {
                        Console.WriteLine(dt.Rows[i][j]);
                    }
                    Console.WriteLine("===================");
                }
            }
        }
       
    }
}
