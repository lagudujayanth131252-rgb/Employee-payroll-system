using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
namespace Practical_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;
            Console.WriteLine("Select Employee Type:");
            Console.WriteLine("1. Full-Time Employee");
            Console.WriteLine("2. Part-Time Employee");
            Console.Write("Enter Your Choice:");
            choice = Convert.ToInt32(Console.ReadLine());
            Employee e1 = null;
            if (choice == 1)
            {
                e1 = new FullTimeEmployee();
            }
            else if (choice == 2)
            {
                e1 = new PartTimeEmployee();
            }
            else
            {
                Console.WriteLine("Invaild Choice");
                return;
            }
            e1.AcceptDetails();
            e1.CalculateSalary();
            e1.DisplayDetails();
        }
    }
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public int BasicSalary { get; set; }
        protected double NetSalary { get; set; }
         public void AcceptDetails()
        {
            Console.Write("Enter Employee ID: ");
            EmployeeId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Employee Name: ");
            EmployeeName = Console.ReadLine();
            Console.Write("Enter Basic Salary: ");
            BasicSalary = Convert.ToInt32(Console.ReadLine());
        }
        public void DisplayDetails()
        {
            Console.WriteLine($"\nEmployee ID : {EmployeeId}");
            Console.WriteLine($"Employee Name : {EmployeeName}");
            Console.WriteLine($"Basic Salary : {BasicSalary}");
            Console.WriteLine($"Net Salary : {NetSalary}");
        }
        public virtual void CalculateSalary()
        {
            NetSalary = BasicSalary;
        }
    }
    public class FullTimeEmployee : Employee
    {
        public FullTimeEmployee()
        {
            Console.WriteLine("Full Time Employee Details");
        }
        public override void CalculateSalary()
        {
            NetSalary = BasicSalary + (BasicSalary * 0.20) + (BasicSalary * 0.10);
        }
    }
    public class PartTimeEmployee : Employee
    {
        public PartTimeEmployee()
        {
            Console.WriteLine("\nPart Time Employee Details");
        }
    }
}

