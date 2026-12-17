namespace ConsoleApp1
{
    internal class ElectricCar : Vehicle
    {
        public double BatteryCapacityKWh { get; private set; }
        public double BatteryKWh { get; private set; }
        public double ConsumptionKWhPer100Km { get; private set; }

        public override string Type
        {
            get { return "ElectricCar"; }
        }

        public ElectricCar(string brand, string model, int year,
            double batteryCapacityKWh, double consumptionKWhPer100Km, double initialBatteryKWh)
            : base(brand, model, year)
        {
            if (batteryCapacityKWh <= 0)
            {
                throw new ArgumentException("Battery capacity must be greater than 0.");
            }

            if (consumptionKWhPer100Km <= 0)
            {
                throw new ArgumentException("Consumption must be greater than 0.");
            }

            if (initialBatteryKWh < 0 || initialBatteryKWh > batteryCapacityKWh)
            {
                throw new ArgumentException("Initial battery must be between 0 and the battery capacity.");
            }

            BatteryCapacityKWh = batteryCapacityKWh;
            ConsumptionKWhPer100Km = consumptionKWhPer100Km;
            BatteryKWh = initialBatteryKWh;
        }

        public void Charge(double kwh)
        {
            if (kwh > 0 && BatteryKWh + kwh <= BatteryCapacityKWh)
            {
                BatteryKWh += kwh;
            }
            else
            {
                Console.WriteLine("Cannot charge: kWh must be greater than 0 and must fit in the battery.");
            }
        }

        public override void Drive(int km)
        {
            if (km <= 0 || !IsRunning)
            {
                base.Drive(km);
                return;
            }

            double requiredKWh = (km / 100.0) * ConsumptionKWhPer100Km;

            if (BatteryKWh < requiredKWh)
            {
                Console.WriteLine("Cannot drive: not enough battery.");
                return;
            }

            base.Drive(km);
            BatteryKWh -= requiredKWh;
        }

        public override void VehicleInfo()
        {
            base.VehicleInfo();
            Console.WriteLine("Battery: " + BatteryKWh + " / " + BatteryCapacityKWh + " kWh");
            Console.WriteLine("Consumption: " + ConsumptionKWhPer100Km + " kWh/100 km");
        }
    }
}
