using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Session_03.Contexts;
using Session_03.Models;

namespace Session_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using Session03DbContext dbContext = new Session03DbContext();

            //dbContext.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;

            #region Data Seeding

            #region Manual Data Seeding
            //Department department01 = new Department()
            //{
            //    DeptName = "HR",
            //    DateOfCreation = new DateOnly(2024, 4, 22)
            //};
            //dbContext.Set<Department>().Add(department01);
            //dbContext.SaveChanges();

            //List<Department> departments = new List<Department>()
            //{
            //    new Department() { DeptName = "IT", DateOfCreation = new DateOnly(2024, 7, 5) },
            //    new Department() { DeptName = "Development", DateOfCreation = new DateOnly(2024, 7, 5) },
            //};

            ////foreach (var dept in departments)
            ////        dbContext.Set<Department>().Add(dept);

            //dbContext.Set<Department>().AddRange(departments);
            //dbContext.SaveChanges();

            #endregion

            #region Dynamic Data Seeding
            //bool Flag = Data.Session03DBContextSeed.DataSeeding(dbContext);
            //if (Flag)
            //    Console.WriteLine("Done :)");
            //else
            //    Console.WriteLine("Not Finished :(");

            #endregion

            #endregion

            #region Related Data Loading
            //var Emp01 = dbContext.Employees.FirstOrDefault(E => E.EmpId == 11);

            //if (Emp01 is not null)
            //{
            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DeptId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");

            //    var EmpDepartment = (from D in dbContext.Set<Department>()
            //                         where D.DeptId == Emp01.DeptId
            //                         select D).FirstOrDefault();

            //    Console.WriteLine($"Department Name : {EmpDepartment?.DeptName}");
            //}

            #region Eager Data Loading
            //var Emp01 = dbContext.Employees.Include(E => E.EmployeeDepartment)
            //                               .ThenInclude(D => D.Floor)
            //                               .Include(E => E.ManagedDepartment)
            //                               .ThenInclude(D => D.Floor)
            //                               .FirstOrDefault(E => E.EmpId == 16);

            //if (Emp01 is not null)
            //{
            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DeptId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");
            //    Console.WriteLine($"Managed Department Name : {Emp01.ManagedDepartment?.DeptName}");
            //    Console.WriteLine($"Managed Department Floor Name : {Emp01.ManagedDepartment?.Floor?.Name}");
            //    Console.WriteLine($"Employee Department Floor Name : {Emp01.EmployeeDepartment?.Floor?.Name}");

            //}


            #endregion

            #region Explicit Data Loading

            #region Example 01
            //var Emp01 = dbContext.Employees.FirstOrDefault(E => E.EmpId == 16);

            //if (Emp01 is not null)
            //{
            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DeptId}");
            //    dbContext.Entry(Emp01).Reference(E => E.EmployeeDepartment).Load();
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");

            //}

            #endregion

            #region Example 02      
            //var Dept01 = dbContext.Set<Department>().FirstOrDefault(D => D.DeptId == 30);
            //if (Dept01 is not null)
            //{
            //    Console.WriteLine($"Department Name : {Dept01.DeptName}");
            //    dbContext.Entry(Dept01).Collection(D => D.Employees).Query().Where(E=>E.Age>25).Load();
            //    foreach (var emp in Dept01.Employees)
            //        Console.WriteLine($"Employee Name : {emp.EmpName}");
            //}

            #endregion

            #endregion

            #region Lazy Data Loading
            //var Emp01 = dbContext.Employees.FirstOrDefault(E => E.EmpId == 16);

            //if (Emp01 is not null)
            //{
            //    Console.WriteLine($"Employee Name : {Emp01.EmpName}");
            //    Console.WriteLine($"Department Id : {Emp01.DeptId}");
            //    Console.WriteLine($"Department Name : {Emp01.EmployeeDepartment?.DeptName}");

            //}

            #endregion

            #endregion

            #region Inner Join - Join()

            #region Department tha has Employees
            // Fluent Syntax
            //var Result = dbContext.Set<Department>().Join(dbContext.Employees,
            //                                              D => D.DeptId,
            //                                              E => E.DeptId,
            //                                              (D, E) => new
            //                                              {
            //                                                  EmployeeId = E.EmpId,
            //                                                  EmployeeName = E.EmpName,
            //                                                  DepartmentId = D.DeptId,
            //                                                  DepartmentName = D.DeptName
            //                                              });

            //foreach (var item in Result)
            //    Console.WriteLine(item);

            // Query Syntax
            //var Result = from D in dbContext.Set<Department>()
            //             join E in dbContext.Employees
            //             on D.DeptId equals E.DeptId
            //             select new
            //             {
            //                 EmployeeId = E.EmpId,
            //                 EmployeeName = E.EmpName,
            //                 DepartmentId = D.DeptId,
            //                 DepartmentName = D.DeptName
            //             };
            //foreach (var item in Result)
            //    Console.WriteLine($"{item}");
            #endregion

            #region Department Manager
            // Fluent Syntax
            //var Result = dbContext.Employees.Join(dbContext.Set<Department>(),
            //                                      E => E.EmpId,
            //                                      D => D.DeptManagerId,
            //                                      (E, D) => new
            //                                      {
            //                                          DepartmentId = D.DeptId,
            //                                          DepartmentName = D.DeptName,
            //                                          ManagerId = E.EmpId,
            //                                          ManagerName = E.EmpName
            //                                      });

            //foreach (var item in Result)
            //    Console.WriteLine(item);

            // Query Syntax
            //var Result = from E in dbContext.Employees
            //             join D in dbContext.Set<Department>()
            //             on E.EmpId equals D.DeptManagerId
            //             select new
            //             {
            //                 DepartmentId = D.DeptId,
            //                 DepartmentName = D.DeptName,
            //                 ManagerId = E.EmpId,
            //                 ManagerName = E.EmpName
            //             };

            //foreach (var item in Result)
            //    Console.WriteLine($"{item}");


            #endregion

            #endregion

            #region Group Join - Left Join()

            #region Example 01
            //Fluent Syntax
            //var Result = dbContext.Set<Department>().GroupJoin(dbContext.Employees,
            //                                                   D => D.DeptId,
            //                                                   E => E.DeptId,
            //                                                   (D, Employees) => new
            //                                                   {
            //                                                       Department = D,
            //                                                       Employees
            //                                                   });
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"DeptId : {item.Department.DeptId},DeptName : {item.Department.DeptName}");
            //    foreach (var emp in item.Employees)
            //        Console.WriteLine($"                          {emp.EmpName}");
            //}

            //Query Syntax
            //var Result = from D in dbContext.Set<Department>()
            //             join E in dbContext.Employees
            //             on D.DeptId equals E.DeptId into Groups
            //             select new
            //             {
            //                 Department = D,
            //                 Employees = Groups
            //             };

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"DeptId : {item.Department.DeptId},DeptName : {item.Department.DeptName}");
            //    foreach (var emp in item.Employees)
            //        Console.WriteLine($"                          {emp.EmpName}");
            //} 

            #endregion

            #region Example 02
            //Fluent Syntax
            //var Result = dbContext.Set<Department>().GroupJoin(dbContext.Employees,
            //                                                   D => D.DeptId,
            //                                                   E => E.DeptId,
            //                                                   (D, Employees) => new
            //                                                   {
            //                                                       Department = D,
            //                                                       Employees
            //                                                   }).Where(R => R.Employees.Count() > 2);
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"DeptId : {item.Department.DeptId},DeptName : {item.Department.DeptName}");
            //    foreach (var emp in item.Employees)
            //        Console.WriteLine($"                          {emp.EmpName}");
            //}

            //Query Syntax
            //var Result = from D in dbContext.Set<Department>()
            //             join E in dbContext.Employees
            //             on D.DeptId equals E.DeptId into Groups
            //             select new
            //             {
            //                 Department = D,
            //                 Employees = Groups
            //             }
            //             into Group
            //             where Group.Employees.Count() > 2
            //             select Group;

            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"DeptId : {item.Department.DeptId},DeptName : {item.Department.DeptName}");
            //    foreach (var emp in item.Employees)
            //        Console.WriteLine($"                          {emp.EmpName}");
            //}

            #endregion

            #endregion

            #region Left Join()
            //var Result = dbContext.Set<Department>().LeftJoin(dbContext.Employees,
            //                                                   D => D.DeptId,
            //                                                   E => E.DeptId,
            //                                                   (D, E) => new
            //                                                   {
            //                                                       D.DeptId,
            //                                                       E.EmpId
            //                                                   });

            //foreach (var d in Result)
            //{
            //    Console.WriteLine(d);
            //}

            //Fluent Syntax
            //var Result = dbContext.Set<Department>().GroupJoin(dbContext.Employees,
            //                                                   D => D.DeptId,
            //                                                   E => E.DeptId,
            //                                                   (D, Employees) => new
            //                                                   {
            //                                                       Department = D,
            //                                                       Employees
            //                                                   }).SelectMany(R => R.Employees.DefaultIfEmpty(),
            //                                                   (R, Employees) => new
            //                                                   {
            //                                                       DepartmentId = R.Department.DeptId ,
            //                                                       DepartmentName = R.Department.DeptName,
            //                                                       EmployeeName = Employees != null ? Employees.EmpName : "No Employee"
            //                                                   });


            ////Query Syntax
            //var Result = from D in dbContext.Set<Department>()
            //             join E in dbContext.Employees
            //             on D.DeptId equals E.DeptId into Groups
            //             select new
            //             {
            //                 Department = D,
            //                 Employees = Groups.DefaultIfEmpty()
            //             }
            //             into Group
            //             from E in Group.Employees
            //             select new
            //             {
            //                 DepartmentId = Group.Department.DeptId,
            //                 DepartmentName = Group.Department.DeptName,
            //                 EmployeeName = E != null ? E.EmpName : "No Employee"
            //             };

            //foreach (var item in Result)
            //    Console.WriteLine(item);

            //foreach (var item in Result)
            //{
            //    //Console.WriteLine($"DeptId : {item.EmpId} , DeptName : {item.EmpName}");
            //    //Console.WriteLine($"DeptId : {item.DeptId} , DeptName : {item.DeptName}");
            //    //Console.WriteLine($"DeptId : {item.Department.DeptId},DeptName : {item.Department.DeptName}");
            //    //foreach (var emp in item.Employees)
            //    //    Console.WriteLine($"                          {emp.EmpName}");
            //}

            #endregion

            #region Cross Join()
            //var Result = from E in dbContext.Employees
            //             from D in dbContext.Set<Department>()
            //             select new
            //             {
            //                 E.EmpName,
            //                 D.DeptName
            //             };

            //Result = dbContext.Employees.SelectMany(E => dbContext.Set<Department>()
            //                            .Select(D => new
            //                            {
            //                                E.EmpName,
            //                                D.DeptName
            //                            }));

            //foreach (var D in Result)
            //{
            //    Console.WriteLine(D);
            //}

            #endregion

        }
    }
}
