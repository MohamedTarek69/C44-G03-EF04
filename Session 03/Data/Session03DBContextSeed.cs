using Session_03.Contexts;
using Session_03.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Session_03.Data
{
    internal static class Session03DBContextSeed
    {
        public static bool DataSeeding(Session03DbContext dbContext)
        {
            try
            {
                if (!dbContext.Employees.Any())
                {
                    //var EmployeesData = File.ReadAllText("D:\\Course .NET\\06 EF Core\\Session 03\\Answer\\C44-G03-EF04\\Session 03\\Data\\employees.json");
                    var EmployeesData = File.ReadAllText("Files\\employees.json");

                    var Employees = JsonSerializer.Deserialize<List<Emploee>>(EmployeesData);

                    if (Employees is not null)
                    {
                        //foreach(var employee in Employees)
                        // dbContext.Employees.Add(employee);
                        dbContext.Employees.AddRange(Employees);
                        dbContext.SaveChanges();
                    }
                }
            }
            catch
            {
                return false;
            }
            return true; 
        }
    }
}
