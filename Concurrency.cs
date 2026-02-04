using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Concurrency
    {
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        SqlDataAdapter da;

        public void concurrencywithwhere()
        {
            try
            {
                //string str = "update contact set age=@ag where contactid=@conid and age=@oag";
                string str = "update contact set age=@ag  where ts=@ots";
                SqlParameter p1 = new SqlParameter("@ag", SqlDbType.Int, 12, "age");
                SqlParameter p2 = new SqlParameter("@ots", SqlDbType.Timestamp, 12, "ts");
                p2.SourceVersion = DataRowVersion.Original;
                //SqlParameter p3 = new SqlParameter("@oag", SqlDbType.Int, 12, "age");
               // p3.SourceVersion = DataRowVersion.Original;


                SqlConnection con = new SqlConnection("Integrated security=true;database=contactmgdb;server=WKSBAN37KELTR02\\SQLEXPRESS;multipleactiveresultsets=true");
                da = new SqlDataAdapter("select * from contact", con);

                SqlCommand cmd = new SqlCommand(str, con);
                cmd.Parameters.Add(p1);
                cmd.Parameters.Add(p2);
                //cmd.Parameters.Add(p3);





                da.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                SqlCommandBuilder cm = new SqlCommandBuilder(da);

                da.Fill(ds, "c");
                da.UpdateCommand = cmd;         //new update command is applied
                dt = ds.Tables["c"];
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //dt.Columns.Count
                    Console.WriteLine(dt.Rows[i][0]);
                    Console.WriteLine(dt.Rows[i][1]);
                    Console.WriteLine(dt.Rows[i][2]);

                }
               // da.ContinueUpdateOnError = true;        //even once updated second time also can get updated
                Console.WriteLine("ENTER THE AGE");
                dt.Rows[0][2] = Console.ReadLine();
                int j = da.Update(dt);
                if (j > 0)
                {
                    Console.WriteLine("SUCCESSFULL");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SOME OTHER USER ALREADY CHANGES THAT");
            }

        }
    }
}
