namespace ConsoleApp1
{
    internal class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; private set; }
        public int MileageKm { get; private set; }
        public bool IsRunning { get; private set; }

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

        public void StartEngine()
        {
            IsRunning = true;
        }

        public void StopEngine()
        {
            IsRunning = false;
        }

        public virtual void Drive(int km)
        {
            if (km > 0 && IsRunning)
            {
                MileageKm += km;
            }
            else
            {
                Console.WriteLine("Cannot drive: km must be greater than 0 and the engine must be running.");
            }
        }

        public virtual void VehicleInfo()
        {
            Console.WriteLine("Type: " + Type);
            Console.WriteLine("Brand: " + Brand);
            Console.WriteLine("Model: " + Model);
            Console.WriteLine("Year: " + Year);
            Console.WriteLine("Mileage: " + MileageKm + " km");

            if (IsRunning)
            {
                Console.WriteLine("Running: Yes");
            }
            else
            {
                Console.WriteLine("Running: No");
            }
        }
    }
}
