using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class adodemo
    {
     //datatable,rowstate
     //4ways to store data in datatable==>sql server,from xml fle,adding like rows.add
     public void DataTableDemo()
        {
            DataTable dt=new DataTable();
            dt.Columns.Add("custid", typeof(int));
            dt.Columns.Add("cusname",typeof(string));
            dt.Columns.Add("age",typeof(int));
            dt.Columns.Add("address",typeof(string));
            dt.PrimaryKey=new DataColumn[] {dt.Columns[0]};     //it is initialised to avoid duplicates
            DataRow dr = dt.NewRow(); //it will consider columns based on datatable dt.empty rows with 4 column will be created
            dr[0] = 100;
            dr[1] = "Arjun";
            dr[2] = 30;
            dr[3] = "chennai";
            DataRow dr1 = dt.NewRow(); //it will consider columns based on datatable dt.empty rows with 4 column will be created
            dr1[0] = 200;
            dr1[1] = "Arjun";
            dr1[2] = 30;
            dr1[3] = "chennai";
            Console.WriteLine(dr.RowState);                     //Rowsate can be unchanged,dettached,added,modified,deleted
            dt.Rows.Add(dr);
            dt.Rows.Add(dr1);
            /*Console.WriteLine(dr.RowState);
            dt.AcceptChanges();                                 //Iw will commit all newly added table records
            dt.Rows[0][1] = "Vijay";
            Console.WriteLine(dr.RowState);
            Console.WriteLine(dr["cusname",DataRowVersion.Original]);   //give record before modification
            Console.WriteLine(dr["cusname", DataRowVersion.Current]);   //give record after modification
           // dr.Delete();
            Console.WriteLine(dr.RowState);*/
            foreach (DataRow row in dt.Rows)
            {
                Console.WriteLine(row[0]);
                Console.WriteLine(row[1]);
                Console.WriteLine(row[2]);
                Console.WriteLine(row[3]);
            }
        }
        public void relationshipdemo()
        {
            DataSet ds=new DataSet();
            DataTable parentdt = new DataTable();
            parentdt.Columns.Add("custid", typeof(int));
            parentdt.Columns.Add("cusname", typeof(string));
            parentdt.Columns.Add("age", typeof(int));
            parentdt.Columns.Add("address", typeof(string));
            DataTable childdt=new DataTable();
            childdt.Columns.Add("orderid", typeof(int));
            childdt.Columns.Add("custid", typeof(int));
            childdt.Columns.Add("products", typeof(string));
            childdt.Columns.Add("price", typeof(int));

             
            ds.Tables.Add(parentdt);
            ds.Tables.Add(childdt);

            DataRelation d = new DataRelation("relationname", parentdt.Columns[0], childdt.Columns[1]);      //relationname can be anything but it cannot be duplicated parent iis primary key and child col is foreign key
            ForeignKeyConstraint aint = new ForeignKeyConstraint("fkkey", parentdt.Columns["custid"], childdt.Columns["custid"]);
            aint.UpdateRule = Rule.Cascade;             //it provides how the data to be bahave in child if parent is modified||cascade helps to up
            aint.DeleteRule = Rule.SetNull;
            childdt.Constraints.Add(aint);

            ds.Relations.Add(d);                //creating relation
            
            parentdt.Rows.Add(100, "raj", 21, "chennai");
            parentdt.Rows.Add(200, "ram", 23, "bangalore");
            childdt.Rows.Add(1, 100, "books", 200);
            childdt.Rows.Add(2, 200, "watches", 500);
            


        DataRow dr1=parentdt.Rows[0];         //if it is deleted data corresponding to primarykey in child aso gets deleted
     dr1.Delete();  
            foreach (DataRow row in parentdt.Rows )
            {
                Console.WriteLine(row[0]);
                Console.WriteLine(row[1]);
                Console.WriteLine(row[2]);
                Console.WriteLine(row[3]);
            }
            foreach (DataRow row in childdt.Rows)
            {
                Console.WriteLine(row[0]);

                Console.WriteLine(row[1]);
                Console.WriteLine(row[2]);
                Console.WriteLine(row[3]);
            }
        }
        //rowfilter deals with data where rowstatefilter does not deal with data
        public void DataViewDem()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("custid", typeof(int));
            dt.Columns.Add("cusname", typeof(string));
            dt.Columns.Add("age", typeof(int));
            dt.Columns.Add("address", typeof(string));

          
            dt.Rows.Add(100, "raj", 21, "chennai");
            dt.Rows.Add(200, "ram", 23, "bangalore");
            dt.Rows.Add(300, "rajesh", 21, "mumbai");
            dt.Rows.Add(400, "ramesh", 23, "pune");
            dt.AcceptChanges();         //FOR MAKING CHANGES AFTERWARDS
            DataView dv= new DataView(dt);
            // add,modify and delete using view
            DataRowView ddv=dv.AddNew();  //datarowview is created
            ddv[0] = 500;
            ddv[1] = "hari";
            ddv[2] = 45;
            ddv[3] = "Andhra";
            ddv.EndEdit();          //data will be updated to datatable
            dv[0][2] = 55;      //modifies in both tabe and view

            //dt.Rows[0][2] = 50;
            //dv.RowFilter = "age>21";        //display age greater than 21
            //to show only records which is newly added
            //dv.RowStateFilter=DataViewRowState.ModifiedCurrent; //TO DISPLAY MODIFIED DATE || .added provides newly added things only
            //dv.RowStateFilter = DataViewRowState.OriginalRows; //orginal table will be displayed
            /* DataRow dr1=dt.Rows[0];
             dr1.Delete();
             dv.RowStateFilter=DataViewRowState.Deleted;   */  //shows the deleted data
            dv.Delete(1); //deletes the first row in both
            dt.AcceptChanges();


            foreach (DataRow item in dt.Rows)

            {
                Console.WriteLine($"{item[0]}       {item[1]}       {item[2]}       {item[3]}");
            }
            Console.WriteLine("++++++++++++++++++++");
            foreach (DataRowView item in dv)
            {
                Console.WriteLine($"{item[0]}       {item[1]}       {item[2]}       {item[3]}");

             
            }
            //Datatablereader
            //it is used when user not allowed to modify the data-->readonly+only forward direction is allowed
            Console.WriteLine("++++++++++++++++++++");
            DataTableReader dtr = new DataTableReader(dt);
            while (dtr.Read())
            {
                Console.WriteLine($"{dtr[0]}        {dtr[1]}        {dtr[2]}        {dtr[3]}");
            }

        }

    }
}
