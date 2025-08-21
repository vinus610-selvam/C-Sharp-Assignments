


using System;
using System.Collections.Generic;
using System.Linq;

namespace OOPS_Practice
{
    
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            List<Employee> employees = new List<Employee>()
            {
                new Employee{ Id=1, Name="John Doe", Department="IT", Salary=5000 },
                new Employee{ Id=2, Name="Jane Smith", Department="HR", Salary=4500 },
                new Employee{ Id=3, Name="Alice Johnson", Department="IT", Salary=6000 },
                new Employee{ Id=4, Name="Bob Brown", Department="Finance", Salary=5500 },
                new Employee{ Id=5, Name="Charlie White", Department="HR", Salary=4800 }
            };

            // 1. Display 
            Console.WriteLine("All Employees:");
            foreach (var emp in employees)
            {
                Console.WriteLine($"{emp.Id}. {emp.Name}, {emp.Department}, ${emp.Salary}");
            }
            Console.WriteLine();

            // 2. Filter Employees by Department (IT)

            Console.WriteLine("Employees in IT Department:");
            var itEmployees = employees.Where(e => e.Department == "IT");
            foreach(var emp in itEmployees)
            {
                Console.WriteLine($"{emp.Name}, {emp.Department}, ${emp.Salary}");
            }
            Console.WriteLine();

            // 3. Sort Employees by Salary (Ascending)
            Console.WriteLine("Employees Sorted by Salary (Ascending):");
            var sortedAsc = employees.OrderBy(e => e.Salary);
            foreach (var emp in sortedAsc)
            {
                Console.WriteLine($"{emp.Name}, {emp.Department}, ${emp.Salary}");
            }
            Console.WriteLine();

            // Sort Employees by Salary (Descending)
            Console.WriteLine("Employees Sorted by Salary (Descending):");
            var sortedDesc = employees.OrderByDescending(e => e.Salary);
            foreach (var emp in sortedDesc)
            {
                Console.WriteLine($"{emp.Name}, {emp.Department}, ${emp.Salary}");
            }
            Console.WriteLine();

            // 4. Group Employees by Department
            Console.WriteLine("Employees Grouped by Department:");
            var grouped = employees.GroupBy(e => e.Department);
            foreach (var group in grouped)
            {
                Console.WriteLine($"{group.Key}:");
                foreach (var emp in group)
                {
                    Console.WriteLine($" {emp.Name}, ${emp.Salary}");
                }
            }
            Console.WriteLine();

            // 5. Find Employee with Highest Salary
            var highestSalaryEmp = employees.OrderByDescending(e => e.Salary).FirstOrDefault();
            Console.WriteLine("Employee with Highest Salary:");
            Console.WriteLine($"{highestSalaryEmp.Name}, {highestSalaryEmp.Department}, ${highestSalaryEmp.Salary}");
            Console.WriteLine();

            // 6. Calculate Average Salary
            var averageSalary = employees.Average(e => e.Salary);
            Console.WriteLine($"Average Salary: ${averageSalary:F2}");

            Console.ReadLine();
        }
    }
}

