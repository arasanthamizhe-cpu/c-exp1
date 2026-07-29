using System;

namespace SimpleOopApp
{
    // 1. Define the blueprint (Class)
    public class Car
    {
        // Fields / Attributes (Data)
        public string model;
        public string color;
        public int year;

        // Method (Behavior)
        public void DisplayInfo()
        {
            Console.WriteLine($"Car Info: {year} {color} {model}");
        }
    }

    // 2. The main execution engine
    class Program
    {
        static void Main(string[] args)
        {
            // Create the first object from the Car blueprint
            Car myFirstCar = new Car();
            myFirstCar.model = "Toyota Corolla";
            myFirstCar.color = "Red";
            myFirstCar.year = 2024;

            // Create a second, completely separate object
            Car mySecondCar = new Car();
            mySecondCar.model = "Tesla Model 3";
            mySecondCar.color = "White";
            mySecondCar.year = 2026;

            // Execute behaviors using the objects
            Console.WriteLine("--- Executing Methods ---");
            myFirstCar.DisplayInfo();
            mySecondCar.DisplayInfo();

            // Prevent the console window from closing instantly
            Console.ReadLine();
        }
    }
}




