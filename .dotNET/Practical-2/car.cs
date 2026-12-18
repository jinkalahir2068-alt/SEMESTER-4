/*A car dealership wants to display details of premium sports cars. Create a Car object 
with Make, Model, Year, FuelType and Horsepower details (use Constructor). */

using System;
using System.Collections.Generic;
using System.Text;

namespace Practical_2
{
    internal class car
    {
        string Make;
        string Model;
        int Year;
        string FuelType;
        int Horsepower;
        public car(string make, string model, int year, string fuelType, int horsepower)
        {
            Make = make;
            Model = model;
            Year = year;
            FuelType = fuelType;
            Horsepower = horsepower;
        }
        public void DisplayCarDetails()
        {
            Console.WriteLine("Car Make: " + Make);
            Console.WriteLine("Car Model: " + Model);
            Console.WriteLine("Car Year: " + Year);
            Console.WriteLine("Car Fuel Type: " + FuelType);
            Console.WriteLine("Car Horsepower: " + Horsepower);
        }
    }
}
