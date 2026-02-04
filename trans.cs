using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Transactions;
namespace ConsoleApp3
{
    internal class trans
    {
        public void Transactionscopeex()
        {
            string str = "Integrated security=true;database=contactmgdb;server=WKSBAN37KELTR02\\SQLEXPRESS;multipleactiveresultsets=true";
            using (TransactionScope scope =new TransactionScope())
            {
                using(SqlConnection con=new SqlConnection(str))
                {
                    con.Open();
                    SqlCommand cmd1 = new SqlCommand("insert into A values(1,'jai')", con);
                    SqlCommand cmd2 = new SqlCommand("insert into B values(2,'jai')", con);
                    cmd1.ExecuteNonQuery();
                    cmd2.ExecuteNonQuery();
                }
                scope.Complete();
                Console.WriteLine("Success");
            }
            
        }
    }
}
