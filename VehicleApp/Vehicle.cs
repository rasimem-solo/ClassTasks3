class Vehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; private set; }
    public double MileageKm { get; private set; }
    public bool IsRunning { get; private set; }

    // Derived classes can override this with their own name
    public virtual string Type
    {
        get { return "Vehicle"; }
    }

    public Vehicle(string brand, string model, int year)
    {
        if (year < 1886)
        {
            throw new ArgumentException("Year cannot be less than 1886.");
        }

        Brand = brand;
        Model = model;
        Year = year;
        MileageKm = 0;
        IsRunning = false;
    }

    public void Start()
    {
        IsRunning = true;
    }

    public void Stop()
    {
        IsRunning = false;
    }

    public void Drive(double km)
    {
        if (km <= 0)
        {
            Console.WriteLine("Km must be greater than 0.");
            return;
        }

        if (!IsRunning)
        {
            Console.WriteLine("Start the engine first.");
            return;
        }

        MileageKm += km;
    }

    public virtual void ShowInfo()
    {
        Console.WriteLine("Type: " + Type);
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Model: " + Model);
        Console.WriteLine("Year: " + Year);
        Console.WriteLine("Mileage: " + MileageKm + " km");
        Console.WriteLine("Running: " + (IsRunning ? "Yes" : "No"));
    }
}
