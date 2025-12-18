using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EFCoreIntro
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public List<Employee> Employees { get; set; } = new List<Employee>();
    }

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }

    public class AppDbContext : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQLEXPRESS;Database=ShopDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            using (AppDbContext db = new AppDbContext())
            {
                db.Database.EnsureCreated();

                while (true)
                {
                    Console.WriteLine("\n--- MENU ---");
                    Console.WriteLine("1. Department yarat");
                    Console.WriteLine("2. Department sil");
                    Console.WriteLine("3. Departmentleri goster");
                    Console.WriteLine("4. Employee yarat");
                    Console.WriteLine("5. Employee sil");
                    Console.WriteLine("6. Employeeleri goster");
                    Console.WriteLine("0. Cixis");
                    Console.Write("Secim: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            Console.Write("Ad: ");
                            string dName = Console.ReadLine();
                            Console.Write("Capacity: ");
                            int cap = int.Parse(Console.ReadLine());
                            db.Departments.Add(new Department { Name = dName, Capacity = cap });
                            db.SaveChanges();
                            break;

                        case "2":
                            Console.Write("ID: ");
                            int delDepId = int.Parse(Console.ReadLine());
                            var depToDel = db.Departments.Find(delDepId);
                            if (depToDel != null) { db.Departments.Remove(depToDel); db.SaveChanges(); }
                            break;

                        case "3":
                            var depts = db.Departments.ToList();
                            foreach (var d in depts)
                                Console.WriteLine($"ID: {d.Id} | Ad: {d.Name} | Limit: {d.Capacity}");
                            break;

                        case "4":
                            Console.Write("Ad: ");
                            string eName = Console.ReadLine();
                            Console.Write("Maas: ");
                            decimal sal = decimal.Parse(Console.ReadLine());
                            Console.Write("Dep ID: ");
                            int depId = int.Parse(Console.ReadLine());

                            var targetDep = db.Departments.Include(d => d.Employees).FirstOrDefault(d => d.Id == depId);

                            if (targetDep != null)
                            {
                                if (targetDep.Employees.Count < targetDep.Capacity)
                                {
                                    db.Employees.Add(new Employee { Name = eName, Salary = sal, DepartmentId = depId });
                                    db.SaveChanges();
                                    Console.WriteLine("Elave edildi.");
                                }
                                else
                                {
                                    Console.WriteLine("Department doludur!");
                                }
                            }
                            break;

                        case "5":
                            Console.Write("ID: ");
                            int empId = int.Parse(Console.ReadLine());
                            var empToDel = db.Employees.Find(empId);
                            if (empToDel != null) { db.Employees.Remove(empToDel); db.SaveChanges(); }
                            break;

                        case "6":
                            var employees = db.Employees.Include(e => e.Department).ToList();
                            foreach (var e in employees)
                                Console.WriteLine($"ID: {e.Id} | Ad: {e.Name} | Maas: {e.Salary} | Dept: {e.Department.Name}");
                            break;

                        case "0": return;
                    }
                }
            }
        }
    }
}