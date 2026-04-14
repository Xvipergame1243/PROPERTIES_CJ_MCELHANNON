using System;

namespace PROPERTIES_CJ_MCELHANNON
{
    internal class Program
    {
        static void Main(string[] args)
        {
            car car = new car();
            car.Make = "Honda";
            car.Model = "Mustang";

            Console.WriteLine($"Make: {car.Make} Model: {car.Model}");

            car car2 = new car();
            car2.Make = "ford";
            car2.Model = "camero";

            Console.WriteLine($"Make: {car2.Make} Model: {car2.Model}");

            car car3 = new car();
            Console.WriteLine($"Make: {car3.Make} Model: {car3.Model}");
        }
    }
}
