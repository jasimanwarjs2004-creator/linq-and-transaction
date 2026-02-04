using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class assignment
    {
         List<employee> list = new List<employee>()
         {
     new employee() {Id=1, Name="Raj", Department="IT", Salary=90000, Experience=8, ManagerId=0},
     new employee() {Id=2, Name="Ravi", Department="IT", Salary=60000, Experience=4, ManagerId=1},
     new employee() {Id=3, Name="Sneha", Department="HR", Salary=50000, Experience=5, ManagerId=1},
     new employee() {Id=4, Name="Kiran", Department="Finance", Salary=70000, Experience=6, ManagerId=1},
     new employee() {Id=5, Name="Meena", Department="IT", Salary=50000, Experience=3, ManagerId=2}
         };
        /*  public void demo()
          {
              double average = list.Average(t=>t.Salary);
              var res = from t in list
                        where t.Salary>average
                        select t;
              foreach (var item in res)
              {
                  Console.WriteLine($"{item.Id}       {item.Name}     {item.Department}      {item.Salary}        {item.Experience}       {item.ManagerId}");
              }
              Console.WriteLine("===========");
              var res2 = list.GroupBy(e => e.Department).SelectMany(g => g.OrderByDescending(e => e.Salary).Take(2));

              foreach (var item in res2)
              {
                  Console.WriteLine($"{item.Id}       {item.Name}     {item.Department}      {item.Salary}        {item.Experience}       {item.ManagerId}");
              }
              Console.WriteLine("============");

              var res3 = from t in list
                         join m in list on t.Id equals m.ManagerId
                         where t.Salary > m.Salary
                         select new { 
                             EmployeeName=t.Name, Employeesalary=t.Salary,Managername=m.Name,ManagerSalary=m.Salary
                         };
              foreach (var item in res3)
              {
                  Console.WriteLine($"{item.EmployeeName}       {item.Employeesalary}     {item.Managername}      {item.ManagerSalary}");
              }
              Console.WriteLine("============");
              var res4 = list.GroupBy(e => e.Salary)
                               .Where(g => g.Count() > 1)
                               .SelectMany(g => g);

              foreach (var item in res4)
              {
                  Console.WriteLine($"{item.Id}       {item.Name}     {item.Department}      {item.Salary}        {item.Experience}       {item.ManagerId}");
              }
              Console.WriteLine("============");

              var res5 = list.Select(e => new
              {
                  e.Id,e.Name,e.Department, e.Salary, e.Experience, e.ManagerId,
                  Level = e.Experience < 3 ? "Junior" :
              e.Experience <= 7 ? "Mid" : "Senior"
              });
              foreach (var item in res5)
              {
                  Console.WriteLine($"{item.Id}       {item.Name}     {item.Department}      {item.Salary}        {item.Experience}       {item.ManagerId}        {item.Level}");
              }
              Console.WriteLine("============");

          }*/
        List<attendence> list3 = new List<attendence>()
        {
    new attendence() {EmployeeId=1, Date=DateTime.Today.AddDays(-1), IsPresent=true},
    new attendence() {EmployeeId=2, Date=DateTime.Today.AddDays(-1), IsPresent=false}
        };

    List<project> lists = new List<project>()
     {
    new project () {ProjectId=101, ProjectName="Payroll", EmployeeId=3},
    new project () {ProjectId=102, ProjectName="ERP", EmployeeId=1},
    new project() { ProjectId = 103, ProjectName = "CRM", EmployeeId = 2 },
    new project() { ProjectId = 104, ProjectName = "MobileApp", EmployeeId = 2 },
    new project() { ProjectId = 105, ProjectName = "Audit", EmployeeId = 4 }
    };

        /* public void demo()
          {
             var res = from e in list
                       join p in lists on e.Id equals p.EmployeeId
                       select new { e.Name, p.ProjectName };

         foreach (var item in res)
         {
             Console.WriteLine($"{item.Name}     {item.ProjectName}");
         }
             Console.WriteLine("==============");
                     var res2 = from e in list
                                         join p in lists on e.Id equals p.EmployeeId into ep
                                         where ep.Count() ==0
                                         select new { e.Name, Projects = ep };

                     foreach (var item in res2)
                     {
                         Console.WriteLine($"{item.Name}");
                     }
                     Console.WriteLine("==============");
                     var res3 = from e in list
                                        join p in lists on e.Id equals p.EmployeeId into ep
                                        select new
                                        {
                                            e.Name,
                                            Count = ep.Count()
                                        };

                     foreach (var item in res3)
                     {
                         Console.WriteLine($"{item.Name}      {item.Count} projects");
                     }
                     Console.WriteLine("==============");
                     var res4 = from e in list
                                         join p in lists on e.Id equals p.EmployeeId into ep
                                         where ep.Count() > 1
                                         select new { e.Name, Projects = ep };

                     foreach (var item in res4)
                     {
                         Console.WriteLine($"{item.Name} works on {item.Projects.Count()} projects");
                     }
                     Console.WriteLine("==============");
                     var res5 = from e in list
                                        join p in lists on e.Id equals p.EmployeeId
                                        group p by e.Department into g
                                        select new { Department = g.Key, Count = g.Count() };

                     foreach (var item in res5)
                     {
                         Console.WriteLine($"{item.Department}       {item.Count} projects");
                     }


                 }*/
        public void demo()
        {
            var res = from e in list
                      join a in list3 on e.Id equals a.EmployeeId into ea
                      select new
                      {
                      e.Name,
                      Percentage = ea.Count(x => x.IsPresent) * 100.0 / ea.Count()
                      };

            foreach (var item in res)
            {
                Console.WriteLine($"{item.Name} {item.Percentage:F2}%");
            }
            Console.WriteLine("=======");
            var res2=res
                    .Where(x => x.Percentage < 80);

        foreach (var item in res2)
        {
             Console.WriteLine($"{item.Name}     {item.Percentage:F2}%");
        }
            Console.WriteLine("=======");
            var res3 = res
                        .Where(x => x.Percentage ==100);

            foreach (var item in res3)
            {
                Console.WriteLine($"{item.Name}     {item.Percentage:F2}%");
            }
            Console.WriteLine("========");
            /*var res4=from e in list
                     join a in list3 on e.Id equals a.EmployeeId 
                     group a by e.Department into g
                  select new { Department = g.Key, AvgAttendance = g.Average(x => x.Count(y => y.IsPresent) * 100.0 / x.Count()) };
            foreach (var item in res4)
            {
                Console.WriteLine($"{item.Department}     {item.Percentage:F2}%");
            }*/

        }

    }
}
