using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oops_Emp_Default_Constractor
{
 
    class Employee
    {
       
        int empId;
        string empName;
        double empSalary;

       
        static string companyName = "TCS";

      
        public void AcceptDetails(int id, string name, double salary)
        {
            empId = id;
            empName = name;
            empSalary = salary;
        }

     
        public void DisplayDetails()
        {
            Console.WriteLine("Employee ID Is     : " + empId);
            Console.WriteLine("Employee Name Is   : " + empName);
            Console.WriteLine("Employee Salary Is : " + empSalary);
            Console.WriteLine("Employee Name Is: " + companyName);

            
        }

     
        public void SalaryHike(double percentage)
        {
            double hikeAmount = empSalary * percentage / 100;
            empSalary = empSalary + hikeAmount;

            Console.WriteLine("Salary after " + percentage + "% hike : " + empSalary);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Employee emp1 = new Employee();

            emp1.AcceptDetails(101, "Anil Kumar", 25000);

            Console.WriteLine("Employee Details");
            emp1.DisplayDetails();

            Console.WriteLine();

            emp1.SalaryHike(10);

            Console.ReadLine();
        }
    }
}
