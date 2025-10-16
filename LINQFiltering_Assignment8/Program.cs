using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQFiltering_Assignment8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee>()
            {
                new Employee{Id=1, Name="John", Department="IT", Salary=60000, DepartmentID=1 },
                new Employee{Id=2, Name="Sarah", Department="HR", Salary=50000, DepartmentID =2},
                new Employee{Id=3, Name="Steve", Department="IT", Salary=70000, DepartmentID=1},
                new Employee{Id=4, Name="Anna", Department="Finance", Salary=80000, DepartmentID=3},
                new Employee{Id=5, Name="Mike", Department="Finance", Salary=65000, DepartmentID=3},
                new Employee{Id=6, Name="John", Department="IT", Salary=60000, DepartmentID=1}
            };

            List<Department> departmentList = new List<Department>()
            {
                new Department{DepartmentId=1, DepartmentName="IT"},
                new Department{DepartmentId=2, DepartmentName="HR"},
                new Department{DepartmentId=3, DepartmentName="Finance"}
            };
            Console.WriteLine("Employee with Salary > 60000");
            var sal = employees.Where(n => n.Salary > 60000);
            foreach (Employee emp in sal)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }
            Console.WriteLine();
            Console.WriteLine("Employee Name and Salary");
            foreach (Employee emp in employees)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }
            Console.WriteLine();
            Console.WriteLine("Employee Sorted by Salary (Descending)");
            var sortedSalary = employees.OrderByDescending(n => n.Salary).ToList();
            foreach (Employee emp in sortedSalary)
            {
                Console.WriteLine(emp.Name + " - " + emp.Salary);
            }
            Console.WriteLine();
            Console.WriteLine("Group By Department");
            var grpempDep = employees.GroupBy(e => e.Department);
            foreach (var group in grpempDep)
            {
                Console.WriteLine($"Department: {group.Key}");
                foreach (var employee in group)
                {
                    Console.WriteLine($" - {employee.Name}");

                }
            }
                Console.WriteLine();
                Console.WriteLine("Inner Join");
                var query = employees.Join(departmentList,
                 emp => emp.Id,
                 dept => dept.DepartmentId,
                 (emp, dept) => new
                 {
                     EmployeeName = emp.Name,
                     DepartmentName = dept.DepartmentName
                  });

                foreach (var item in query)
                {
                    Console.WriteLine($"Employee: {item.EmployeeName}, Department: {item.DepartmentName}");
                }
                Console.WriteLine();
                Console.WriteLine("Distinct Employee Name");
                var Distinct = employees.Distinct();
                foreach (Employee emp in Distinct)
                {
                    Console.Write(emp.Name + ", ");
                }
                Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Pagination (Page2)");
                var pagination = employees.Skip(2).Take(2);
                foreach (Employee emp in pagination)
                {
                    Console.WriteLine("Employee " + emp.Id + ": " + emp.Name);
                }
            }
        }
    }

