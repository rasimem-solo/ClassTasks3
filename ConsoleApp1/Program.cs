using ConsoleApp1;

Vehicle? v = null;

while (v == null)
{
    Console.WriteLine("1 - Car");
    Console.WriteLine("2 - ElectricCar");
    int type = ReadInt("Choose: ");

    if (type != 1 && type != 2)
    {
        Console.WriteLine("Wrong choice!");
        continue;
    }

    Console.Write("Brand: ");
    string brand = Console.ReadLine() ?? "";

    Console.Write("Model: ");
    string model = Console.ReadLine() ?? "";

    int year = ReadInt("Year: ");

    try
    {
        if (type == 1)
        {
            double capacity = ReadDouble("Fuel capacity (L): ");
            double consumption = ReadDouble("Fuel consumption (L/100 km): ");
            double fuel = ReadDouble("Initial fuel (L): ");
            v = new Car(brand, model, year, capacity, consumption, fuel);
        }
        else
        {
            double capacity = ReadDouble("Battery capacity (kWh): ");
            double consumption = ReadDouble("Consumption (kWh/100 km): ");
            double battery = ReadDouble("Initial battery (kWh): ");
            v = new ElectricCar(brand, model, year, capacity, consumption, battery);
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine("Error: " + ex.Message);
        Console.WriteLine();
    }
}

int choice = -1;

while (choice != 0)
{
    Console.WriteLine();
    Console.WriteLine("1 - Start engine");
    Console.WriteLine("2 - Stop engine");
    Console.WriteLine("3 - Drive");
    Console.WriteLine("4 - Refuel / Charge");
    Console.WriteLine("5 - Vehicle info");
    Console.WriteLine("0 - Exit");
    choice = ReadInt("Choose: ");

    if (choice == 1)
    {
        v.StartEngine();
    }
    else if (choice == 2)
    {
        v.StopEngine();
    }
    else if (choice == 3)
    {
        int km = ReadInt("Km: ");
        v.Drive(km);
    }
    else if (choice == 4)
    {
        if (v is Car car)
        {
            car.Refuel(ReadDouble("Liters: "));
        }
        else if (v is ElectricCar electricCar)
        {
            electricCar.Charge(ReadDouble("kWh: "));
        }
    }
    else if (choice == 5)
    {
        v.VehicleInfo();
    }
    else if (choice != 0)
    {
        Console.WriteLine("Wrong choice!");
    }
}

int ReadInt(string text)
{
    Console.Write(text);
    int number;

    while (!int.TryParse(Console.ReadLine(), out number))
    {
        Console.Write("Enter a whole number: ");
    }

    return number;
}

double ReadDouble(string text)
{
    Console.Write(text);
    double number;

    while (!double.TryParse(Console.ReadLine(), out number))
    {
        Console.Write("Enter a number: ");
    }

    return number;
}
