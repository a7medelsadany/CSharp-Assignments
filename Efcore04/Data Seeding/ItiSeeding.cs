using Efcore02.Data;
using Efcore02.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Efcore02.Data_Seeding
{
    public static class ItiSeeding
    {
        public static bool DataSeeding(itiDbContext dbContext)
        {
            try
            {
                #region Department
                if (!dbContext.Departments.Any())
                {
                    var DepartmentData = File.ReadAllText("Files\\departments.json");
                    var Departments = JsonSerializer.Deserialize<List<models.Department>>(DepartmentData);
                    if (Departments?.Count > 0)
                    {
                        dbContext.AddRange(Departments);
                        dbContext.SaveChanges();
                    }
                }
                #endregion
                #region Employee
                if (!dbContext.Employees.Any())
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "Files", "employees.json");
                    var EmployeeData = File.ReadAllText(path);

                    var Employees = JsonSerializer.Deserialize<List<models.Employee>>(EmployeeData);
                    if (Employees?.Count > 0)
                    {
                        dbContext.AddRange(Employees);
                        dbContext.SaveChanges();
                    }
                   

                }
                    #endregion
                    return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
