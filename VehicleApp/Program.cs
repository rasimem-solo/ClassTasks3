Vehicle vehicle = new Vehicle("Toyota", "Corolla", 2018);

vehicle.Drive(50);      // engine is off
vehicle.Start();
vehicle.Drive(-10);     // km must be positive
vehicle.Drive(120000);
vehicle.ShowInfo();

Console.WriteLine();

vehicle.Stop();
vehicle.ShowInfo();

Console.WriteLine();

try
{
    Vehicle oldVehicle = new Vehicle("Test", "Old", 1800);
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
