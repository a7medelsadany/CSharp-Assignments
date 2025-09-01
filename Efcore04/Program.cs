using Efcore02.Data;
using Efcore02.Data_Seeding;
using System.Xml;
using Microsoft.EntityFrameworkCore;
using Efcore02.models;

namespace Efcore02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using itiDbContext dbContext = new itiDbContext();
            #region Data Seeding
            ItiSeeding.DataSeeding(dbContext);
            #endregion
            #region Load Navigationl property
            #region Egar
            //var employeeWithDepartment = dbContext.Employees.Include(e => e.EmployeeDepartment).FirstOrDefault(e => e.Id == 1);
            //if (employeeWithDepartment is not null)
            //{
            //    Console.WriteLine($"employeeID: {employeeWithDepartment.Id}");
            //    Console.WriteLine($"employeeName: {employeeWithDepartment.Name}");
            //    Console.WriteLine($"departmentfk: {employeeWithDepartment.EmployeeDepartment.DeptName}");
            //} 
            #endregion
            #region Explicit Loading
            #region Example 1
            //var employeeWithDepartment = dbContext.Employees.FirstOrDefault(e => e.Id == 1);
            //dbContext.Entry(employeeWithDepartment).Reference(e => e.EmployeeDepartment).Load();
            //if (employeeWithDepartment is not null)
            //{
            //    Console.WriteLine($"employeeID: {employeeWithDepartment.Id}");
            //    Console.WriteLine($"employeeName: {employeeWithDepartment.Name}");
            //    Console.WriteLine($"departmentfk: {employeeWithDepartment.EmployeeDepartment.DeptName}");
            //} 
            #endregion
            #region EXample 2
            //var DepartmentWithEmployees=dbContext.Departments.FirstOrDefault(d => d.Id == 1);
            //dbContext.Entry(DepartmentWithEmployees).Reference(d=>d.Employees).Load();
            //if(DepartmentWithEmployees is not null)
            //{
            //    Console.WriteLine($"DepartmentID: {DepartmentWithEmployees.Id}");
            //    Console.WriteLine($"DepartmentName: {DepartmentWithEmployees.DeptName}");
            //    foreach (var emp in DepartmentWithEmployees.Employees)
            //    {
            //        Console.WriteLine($"employeeID: {emp.Id}");
            //        Console.WriteLine($"employeeName: {emp.Name}");
            //    }
            //}
            #endregion
            #endregion
            #region Lazy Loading
            //var employeeDepartment = dbContext.Employees.FirstOrDefault(e => e.Id == 1);
            //if (employeeDepartment is not null)
            //{
            //    Console.WriteLine($"employeeID: {employeeDepartment.Id}");
            //    Console.WriteLine($"employeeName: {employeeDepartment.Name}");
            //    Console.WriteLine($"departmentfk: {employeeDepartment.EmployeeDepartment.DeptName}");
            //}
            #endregion
            #endregion
            #region GroupJoin
            #region example01
            #region fluent
            //var DepartmentWithEmployee = dbContext.Departments.GroupJoin(dbContext.Employees,
            //        d => d.Id,
            //        e => e.FKDepartmentDeptId,
            //        (Department, Employees) => new
            //        {
            //            Department,
            //            Employees
            //        }).Where(x => x.Employees.Count() > 0); 
            #endregion
            #region query
            //var DepartmentWithEmployee = (from d in dbContext.Departments
            //                             join e in dbContext.Employees
            //                             on d.Id equals e.Id into Emp
            //                             select new
            //                             {
            //                                 Department = d,
            //                                 Employees = Emp
            //                             }).Where(x=>x.Employees.Count()>0); 
            #endregion
            //foreach (var item in DepartmentWithEmployee)
            //{
            //    Console.WriteLine($"department id : {item.Department.Id}::departmentName : {item.Department.DeptName}");
            //    foreach (var emp in item.Employees) {
            //        Console.WriteLine($"employeeID : {emp.Id} :: employeeName : {emp.Name}");
            //    }
            //} 
            #endregion
            #region example02
            //var result = (from e in dbContext.Employees
            //              join d in dbContext.Departments
            //              on e.Id equals d.Id into dept
            //              select new
            //              {
            //                  Employees = e,
            //                  Departments = dept
            //              }).Where(x=>x.Departments.Count()>0);
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"employeeID: {item.Employees.Id}::employeeName: {item.Employees.Name}");
            //    foreach(var d in item.Departments)
            //    {
            //        Console.WriteLine($"departmentID: {d.Id}::departmentName: {d.DeptName}");
            //    }
            //}
            #endregion
            #endregion
            #region Grud operations on employee table
            Employee emp01 = new Employee()
            {
                Name="Ahmed",
                Age=22,
                EmailAddress="ahmed123@gmail.com",
                Salary=20000,
                phoneNumber=01114444584
            };
            Employee emp02 = new Employee()
            {
                Name = "Ayman",
                Age = 32,
                EmailAddress = "ayman@gmail.com",
                Salary = 10000,
                phoneNumber = 01114434584
            };
            Employee emp03 = new Employee()
            {
                Name = "aya",
                Age = 24,
                EmailAddress = "aya@gmail.com",
                Salary = 13000,
                phoneNumber = 01114352125
            };
            Employee emp04 = new Employee()
            {
                Name = "sayed",
                Age = 26,
                EmailAddress = "sayed@gmail.com",
                Salary = 17000,
                phoneNumber = 01112436784
            };
            #region insert
            //dbContext.Add(emp01);
            //dbContext.Add(emp02);
            //dbContext.Add(emp03);
            //dbContext.Add(emp04);
            //dbContext.SaveChanges();
            //Console.WriteLine($"emp01 {emp01.Name}");
            //Console.WriteLine($"emp02 {emp02.Name}"); 
            #endregion
            #region read
            //var employee = dbContext.Employees.Where(e => e.Id == 12).FirstOrDefault();
            //Console.WriteLine(employee?.Name??"not found");
            #endregion
            #region update
            //var employee = dbContext.Employees.Where(e => e.Id == 12).FirstOrDefault();
            //employee.Name = "Heba";
            //dbContext.SaveChanges();
            #endregion
            #region remove
            //var employee = dbContext.Employees.Where(e => e.Id == 12).FirstOrDefault();
            //dbContext.Employees.Remove(employee);
            //dbContext.SaveChanges();
            #endregion
            #endregion
        }
    }
}
