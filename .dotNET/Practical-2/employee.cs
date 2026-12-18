/*Write a program to create a class named Employee with Emp_ID, Name, 
Department, Designation and Salary as data members & also create a member 
function like GetEmpDetails() and DisplayEmpDetails() for five different employee 
objects. */
using System;
using System.Collections.Generic;
using System.Text;

namespace Practical_2
{
    internal class employee
    {
        int Emp_ID;
        string Name;
        string Department;
        string Designation;
        float Salary;
        public void GetEmpDetails()
        {
            Console.WriteLine("Enter Employee ID: ");
            Emp_ID = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Employee Name: ");
            Name = Console.ReadLine();

            Console.WriteLine("Enter Employee Department: ");
            Department = Console.ReadLine();

            Console.WriteLine("Enter Employee Designation: ");
            Designation = Console.ReadLine();

            Console.WriteLine("Enter Employee Salary: ");
            Salary = float.Parse(Console.ReadLine());
        }
        public void DisplayEmpDetails()
        {
            Console.WriteLine("Employee ID: " + Emp_ID);
            Console.WriteLine("Employee Name: " + Name);
            Console.WriteLine("Employee Department: " + Department);
            Console.WriteLine("Employee Designation: " + Designation);
            Console.WriteLine("Employee Salary: " + Salary);
        }
    }
}
