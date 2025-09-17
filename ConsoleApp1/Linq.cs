using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    #region lINQ 
    //class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        // Sample Data
    //        var employees = new List<Employee>
    //            {
    //                new Employee { Id = 1, Name = "Ajay", Salary = 60000, DepartmentId = 1, IsActive = true },
    //                new Employee { Id = 2, Name = "Rohit", Salary = 40000, DepartmentId = 1, IsActive = true },
    //                new Employee { Id = 3, Name = "Priya", Salary = 90000, DepartmentId = 2, IsActive = false },
    //                new Employee { Id = 4, Name = "Neha", Salary = 30000, DepartmentId = 2, IsActive = true },
    //            };

    //        var departments = new List<Department>
    //            {
    //                new Department { Id = 1, Name = "HR" },
    //                new Department { Id = 2, Name = "IT" }
    //            };

    //        // === Filtering ===
    //        Console.WriteLine("Filtering (Salary > 50000):");
    //        foreach (var e in employees.Where(e => e.Salary > 50000))
    //            Console.WriteLine(e.Name);

    //        // === Projection ===
    //        Console.WriteLine("\nProjection (Names Only):");
    //        Console.WriteLine(string.Join(", ", employees.Select(e => e.Name)));

    //        // === Sorting ===
    //        Console.WriteLine("\nSorting by Salary Desc:");
    //        foreach (var e in employees.OrderByDescending(e => e.Salary))
    //            Console.WriteLine($"{e.Name} - {e.Salary}");

    //        // === Grouping ===
    //        Console.WriteLine("\nGrouping by DepartmentId:");
    //        var groups = employees.GroupBy(e => e.DepartmentId);
    //        foreach (var g in groups)
    //            Console.WriteLine($"Dept {g.Key} -> Count={g.Count()}");

    //        // === Join ===
    //        Console.WriteLine("\nJoining Employee with Department:");
    //        var empWithDept = employees.Join(departments,
    //                        e => e.DepartmentId,
    //                        d => d.Id,
    //                        (e, d) => new { e.Name, Dept = d.Name });
    //        foreach (var item in empWithDept)
    //            Console.WriteLine($"{item.Name} - {item.Dept}");

    //        // === Aggregates ===
    //        Console.WriteLine("\nAggregates:");
    //        Console.WriteLine($"Count: {employees.Count()}");
    //        Console.WriteLine($"Sum: {employees.Sum(e => e.Salary)}");
    //        Console.WriteLine($"Max: {employees.Max(e => e.Salary)}");
    //        Console.WriteLine($"Average: {employees.Average(e => e.Salary)}");

    //        // === Quantifiers ===
    //        Console.WriteLine("\nQuantifiers:");
    //        Console.WriteLine("Any High Salary (>80000)? " + employees.Any(e => e.Salary > 80000));
    //        Console.WriteLine("All Active? " + employees.All(e => e.IsActive));

    //        // === Element Operators ===
    //        Console.WriteLine("\nElement Operators:");
    //        Console.WriteLine("First: " + employees.First().Name);
    //        Console.WriteLine("Last: " + employees.Last().Name);

    //        // === Set Operators ===
    //        Console.WriteLine("\nSet Operators:");
    //        var arr1 = new[] { 1, 2, 3 };
    //        var arr2 = new[] { 3, 4, 5 };
    //        Console.WriteLine("Union: " + string.Join(", ", arr1.Union(arr2)));
    //        Console.WriteLine("Intersect: " + string.Join(", ", arr1.Intersect(arr2)));
    //        Console.WriteLine("Except: " + string.Join(", ", arr1.Except(arr2)));

    //        // === Partitioning ===
    //        Console.WriteLine("\nPartitioning:");
    //        Console.WriteLine("Take 2: " + string.Join(", ", employees.Take(2).Select(e => e.Name)));
    //        Console.WriteLine("Skip 2: " + string.Join(", ", employees.Skip(2).Select(e => e.Name)));

    //        // === Conversion ===
    //        Console.WriteLine("\nConversion:");
    //        var dict = employees.ToDictionary(e => e.Id, e => e.Name);
    //        Console.WriteLine("Dictionary[1] = " + dict[1]);

    //        // === Concatenation ===
    //        Console.WriteLine("\nConcatenation:");
    //        var moreEmps = new List<Employee>
    //            {
    //                new Employee { Id = 5, Name = "Karan", Salary = 45000, DepartmentId = 1 }
    //            };
    //        var concat = employees.Concat(moreEmps);
    //        Console.WriteLine("Total Employees: " + concat.Count());

    //        // === Equality ===
    //        Console.WriteLine("\nEquality:");
    //        var a = new[] { 1, 2, 3 };
    //        var b = new[] { 1, 2, 3 };
    //        Console.WriteLine("SequenceEqual: " + a.SequenceEqual(b));

    //        Console.WriteLine("\n=== Done ===");
    //        Console.ReadLine();
    //    }
    //}

    //class Employee
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public double Salary { get; set; }
    //    public int DepartmentId { get; set; }
    //    public bool IsActive { get; set; }
    //}

    //class Department
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //}

    #endregion
}