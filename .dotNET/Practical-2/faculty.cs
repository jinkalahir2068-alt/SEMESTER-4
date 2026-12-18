/*Write a program to create a class named Faculty with ID, Name, Age, Weight and 
Height as data members & also create a member function like GetFacultyDetails() 
and DisplayFacultyDetails().*/ 
using System;
using System.Collections.Generic;
using System.Text;

namespace Practical_2
{
    internal class faculty
    {
        int ID;
        string Name;
        int Age;
        float Weight;
        float Height;
        public void GetFacultyDetails()
        {
            Console.WriteLine("Enter Faculty ID: ");
            ID = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Faculty Name: ");
            Name = Console.ReadLine();

            Console.WriteLine("Enter Faculty Age: ");
            Age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Faculty Weight: ");
            Weight = float.Parse(Console.ReadLine());

            Console.WriteLine("Enter Faculty Height: ");
            Height = float.Parse(Console.ReadLine());
        }
        public void DisplayFacultyDetails()
        {
            Console.WriteLine("Faculty ID: " + ID);
            Console.WriteLine("Faculty Name: " + Name);
            Console.WriteLine("Faculty Age: " + Age);
            Console.WriteLine("Faculty Weight: " + Weight);
            Console.WriteLine("Faculty Height: " + Height);
        }

    }
}
