namespace Properties_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // This is assigning the cars make and model to a new object and then printing it to the console.
            Car car = new Car();
            car.Make = "Ford";
            car.Model = "Mustang";

            Console.WriteLine($"Car 1: Make = {car.Make}, Model = {car.Model}");

            // This is also assigning the cars make and model to a new object and then printing it to the console.
            Car car2 = new Car();
            car2.Make = "Honda";
            car2.Model = "Civic";

            Console.WriteLine($"Car 2: Make = {car2.Make}, Model = {car2.Model}");
        }
    }
}
