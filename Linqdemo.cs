using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Linqdemo
    {
        List<customer> list = new List<customer>()
            {
                new customer(){custid=100,custname="jasim",age=19,address="chennai"},
                new customer(){custid=101,custname="vimal",age=20,address="chennai"},
                new customer(){custid=102,custname="rajesh",age=22,address="bangalore"},
                new customer(){custid=103,custname="harish",age=21,address="chennai"},
                new customer(){custid=104,custname="maclin",age=24,address="chennai"},
                new customer(){custid=105,custname="hema",age=29,address="bangalore"}
            };
       /* public void demo6()
        {
            var res=(from t in list
                    select t).ToList();
            list.Add(new customer() { custid = 106, custname = "MJ", age = 20, address = "chennai" });
            list.Add(new customer() { custid = 107, custname = "SUKIRAJ", age = 28, address = "chennai" });
            foreach (var item in res)
            {
                Console.WriteLine($"{item.custid}       {item.custname}     {item.age}      {item.address}");
            }
        }
        public void demo7()     //how to filter rows and using alias
        {
            var res = from t in list
                      select new { t.custid, t.custname };
                      foreach (var item in res)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
        }
        public void demo8()     //how to filter rows and using alias
        {
            var res = from t in list
                      select new {customerid= t.custid, customername=t.custname };
            foreach (var item in res)
            {
                Console.WriteLine($"{item.customerid}       {item.customername}");
            }
        }*/
       /*public void demo9()
        {
            int[] num1 = { 1, 2, 3, 4, 5, 6 };
            int[] num2 = { 6, 4, 2, 7, 8, 9 };
            var res=from t1 in num1 
                    from t2 in num2
                    where t1==t2
                    orderby t1 descending
                    select t2;
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }
        }*/
     /*  public void demo10() //lambda expression
        {

            var res = list.Where(t => t.address == "chennai");
            foreach (var item in res)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }

        }
     */
    /* public void demo11()
        {
            //partition operators
            var res = list.Take(1);     //only take the row mentioned
            foreach (var item in res)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
            var res2 = list.Skip(1);        //neglect the row mentioned
            foreach (var item in res2)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
            Console.WriteLine("====");
            var res3 = list.TakeWhile(t => t.age != 24);        //keep on printing until the condition satisfies
            foreach (var item in res3)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
            Console.WriteLine("====");
            var res4 = list.SkipWhile(t => t.age != 24);        //printing starts after the condition satisfies
            foreach (var item in res4)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }

        }*/
    /*public void demo12()
        {
            int[] num1 = { 1, 2, 3, 4, 5, 6 };
            int[] num2 = { 6, 4, 2, 7,8, 9 };
            //except-->print data in first array and not in the second array
            var res=num1.Except(num2);
            foreach (var item in res)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("====");
            var res1 = num1.Intersect(num2);
            foreach (var item in res1)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("====");
            var res3 = num1.Union(num2);
            foreach (var item in res3)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("====");
            var res4 = num2.Distinct(); 
            foreach (var item in res4)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("====");

        }*/
 /*   public void demo13()
        {
            //ANY->atleast one condition has to be satisfied
            //AND->all condition needs to be satisfied
            //output will be boolean
            var res = list.Any(list => list.age > 25);
            Console.WriteLine(res);
            var res1 = list.All(list => list.age >= 20);
            Console.WriteLine(res1);
        }*/
        public void demo14()
        {
            var res = list.TakeWhile(t => t.age >= 20).Skip(1);
           
            foreach (var item in res)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
            Console.WriteLine("=======");
            var res1 = list.OrderByDescending(t => t.age).Take(2).Skip(1);
            foreach (var item in res1)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
            Console.WriteLine("=======");
            var res2 = list.Where(t => t.age > 20).OrderByDescending(t => t.age);
            foreach (var item in res2)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
            Console.WriteLine("=======");
            var res3 = list.Where(t => t.address=="bangalore").Count(); //count of address as bangalore
            Console.WriteLine(res3);
            Console.WriteLine("=======");
            var res4 = list.Where(t => t.custname.EndsWith("m")).Select(t=>new {t.custid, t.custname});
            foreach (var item in res4)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }

            /*foreach (var item in res3)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
            Console.WriteLine("=======");
            var res1 = list.Where(t => t.age >= 10).OrderBy(t => t.age).Take(2);
            foreach (var item in res1)
            {
                Console.WriteLine($"{item.custid}       {item.custname}");
            }
          */

        }

        /*public void demo()
        {
            int[] data = { 10,20,45,78,56,99 };
            var res = from t in data
                      where t.isEven()
                      select t;
            public void demo8()     //how to filter rows and using alias
        {
            var res = from t in list
                      select new {customerid= t.custid, customername=t.custname };
            foreach (var item in res)
            {
                Console.WriteLine($"{item.customerid}       {item.customername}");
            }
        }
        }
        public void demo3()
        {
            
            var res = from t in list
                      where t.address=="bangalore"
                      select t;
            foreach(var item in res)
            {
                Console.WriteLine($"{item.custid}       {item.custname}     {item.age}      {item.address}");
            }
            Console.WriteLine("====================");
            var res1 = from t in list
                      where t.custname.StartsWith("j") && t.age>19
                      select t;
            foreach (var item in res1)
            {
                Console.WriteLine($"{item.custid}       {item.custname}     {item.age}      {item.address}");
            }
            Console.WriteLine("====================");
            var res2 = from t in list
                      where t.custid>104 
                      orderby t.custid descending
                      select t;
            foreach (var item in res2)
            {
                Console.WriteLine($"{item.custid}       {item.custname}     {item.age}      {item.address}");
            }
            Console.WriteLine("====================");
            var res3 = from t in list
                      where (t.custid>100 && t.custid<104) || t.age>25
                      select t;
            foreach (var item in res3)
            {
                Console.WriteLine($"{item.custid}       {item.custname}     {item.age}      {item.address}");
            }
            Console.WriteLine("====================");
            int[] data = { 20,24 };
             var res4 = from t in list
                       where data.Contains(t.age)
                       select t;
             foreach (var item in res4)
             {
                 Console.WriteLine($"{item.custid}       {item.custname}     {item.age}      {item.address}");
             }
        }

    }
    public static class myclass
    {
        public static bool isEven(this int i)
        {

            return (i % 2 == 0);
        }
    }*/
    }

}
