namespace ConsoleApp1
{
    internal class Car : Vehicle
    {
        public double FuelCapacityLiters { get; private set; }
        public double FuelLiters { get; private set; }
        public double FuelConsumptionPer100Km { get; private set; }

        public override string Type
        {
            get { return "Car"; }
        }

        public Car(string brand, string model, int year,
            double fuelCapacityLiters, double fuelConsumptionPer100Km, double initialFuelLiters)
            : base(brand, model, year)
        {
            if (fuelCapacityLiters <= 0)
            {
                throw new ArgumentException("Fuel capacity must be greater than 0.");
            }

            if (fuelConsumptionPer100Km <= 0)
            {
                throw new ArgumentException("Fuel consumption must be greater than 0.");
            }

            if (initialFuelLiters < 0 || initialFuelLiters > fuelCapacityLiters)
            {
                throw new ArgumentException("Initial fuel must be between 0 and the fuel capacity.");
            }

            FuelCapacityLiters = fuelCapacityLiters;
            FuelConsumptionPer100Km = fuelConsumptionPer100Km;
            FuelLiters = initialFuelLiters;
        }

        public void Refuel(double liters)
        {
            if (liters > 0 && FuelLiters + liters <= FuelCapacityLiters)
            {
                FuelLiters += liters;
            }
            else
            {
                Console.WriteLine("Cannot refuel: liters must be greater than 0 and must fit in the tank.");
            }
        }

        public override void Drive(int km)
        {
            if (km <= 0 || !IsRunning)
            {
                base.Drive(km);
                return;
            }

            double requiredLiters = (km / 100.0) * FuelConsumptionPer100Km;

            if (FuelLiters < requiredLiters)
            {
                Console.WriteLine("Cannot drive: not enough fuel.");
                return;
            }

            base.Drive(km);
            FuelLiters -= requiredLiters;
        }

        public override void VehicleInfo()
        {
            base.VehicleInfo();
            Console.WriteLine("Fuel: " + FuelLiters + " / " + FuelCapacityLiters + " L");
            Console.WriteLine("Fuel consumption: " + FuelConsumptionPer100Km + " L/100 km");
        }
    }
}
