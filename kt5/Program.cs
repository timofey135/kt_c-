using System;

namespace kt5
{
    public interface IExtremeTransport
    {
        bool CanDoStunts { get; }
        void PerformStunt();
        double RiskFactor { get; }
    }

    // Создаем конкретную реализацию водителя вместо абстрактного класса
    public class Driver
    {
        private string _name;
        private double _driverSkill;

        public string Name
        {
            get => _name;
            set => _name = value ?? throw new ArgumentNullException(nameof(Name));
        }

        public double DriverSkill
        {
            get => _driverSkill;
            set => _driverSkill = Math.Clamp(value, 0.0, 1.0);
        }

        public Driver(string name, double driverSkill)
        {
            Name = name;
            DriverSkill = driverSkill;
        }
    }

    // Абстрактный класс транспорта
    public abstract class Transport
    {
        private Driver _pilot;
        private string _model;

        public Driver Pilot
        {
            get => _pilot;
            set => _pilot = value ?? throw new ArgumentNullException(nameof(Pilot));
        }

        public string Model
        {
            get => _model;
            set => _model = value ?? throw new ArgumentNullException(nameof(Model));
        }

        protected Transport(Driver pilot, string model)
        {
            Pilot = pilot;
            Model = model;
        }

        public virtual double MaxSpeed()
        {
            const double baseSpeed = 100.0;
            double skillBonus = Pilot.DriverSkill * 200.0;
            return baseSpeed + skillBonus;
        }

        public abstract double FuelConsumption { get; }
        public abstract string TransportType { get; }
        public abstract void StartMoving();
    }

    public class SportsCar : Transport, IExtremeTransport
    {
        private const double SpeedMultiplier = 1.5;
        private const double DefaultRiskFactor = 0.8;
        private const double FuelConsumptionRate = 15.5;

        public SportsCar(Driver pilot, string model) : base(pilot, model)
        {
        }

        public override double MaxSpeed()
        {
            const double baseSpeed = 100.0;
            double skillBonus = Pilot.DriverSkill * 200.0;
            return (baseSpeed + skillBonus) * SpeedMultiplier;
        }

        public bool CanDoStunts => true;

        public double RiskFactor => DefaultRiskFactor * (1.0 - Pilot.DriverSkill);

        public void PerformStunt()
        {
            Console.WriteLine($"SportsCar {Model} vopolnaet truk!");
        }

        public override double FuelConsumption => FuelConsumptionRate;

        public override string TransportType => "Sports Car";

        public override void StartMoving()
        {
            Console.WriteLine($"SportsCar {Model} zavolsa s rovom dvigatela!");
        }
    }

    public class Taxi : Transport
    {
        private const double LowFuelConsumption = 8.0;

        public Taxi(Driver pilot, string model) : base(pilot, model)
        {
        }

        public override double FuelConsumption => LowFuelConsumption;

        public override string TransportType => "Taxi";

        public override void StartMoving()
        {
            Console.WriteLine($"Taxi {Model} plavno nachinaet dvigenie.");
        }
    }

    public class Airplane : Transport, IExtremeTransport
    {
        private const double HugeSpeedBase = 500.0;
        private const double HugeSpeedSkillBonus = 300.0;
        private const double AirplaneRiskFactor = 0.9;
        private const double AirplaneFuelConsumption = 45.0;

        public Airplane(Driver pilot, string model) : base(pilot, model)
        {
        }

        public override double MaxSpeed()
        {
            return HugeSpeedBase + (Pilot.DriverSkill * HugeSpeedSkillBonus);
        }

        public bool CanDoStunts => false;

        public double RiskFactor => AirplaneRiskFactor;

        public void PerformStunt()
        {
            Console.WriteLine(CanDoStunts
                ? $"Airplane {Model} veberaet figyry veshego pilotaga!"
                : $"Airplane {Model} ne prednaznachen dla trecov! Ato opasno!");
        }

        public override double FuelConsumption => AirplaneFuelConsumption;

        public override string TransportType => "Airplane";

        public override void StartMoving()
        {
            Console.WriteLine($"Airplane {Model} nachinaet razgon po vzlotno polose!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Создаем конкретных водителей (теперь Driver - это обычный класс, не абстрактный)
            var driver1 = new Driver("John Doe", 0.8);
            var driver2 = new Driver("Jane Smith", 0.5);
            var driver3 = new Driver("Bob Johnson", 0.3);

            var sportsCar = new SportsCar(driver1, "Ferrari F8");
            var taxi = new Taxi(driver2, "Toyota Camry");
            var airplane = new Airplane(driver3, "Boeing 747");

            // Демонстрация работы
            Console.WriteLine("=== Testirovanie transportnh sredstv ===\n");

            TestTransport(sportsCar);
            TestTransport(taxi);
            TestTransport(airplane);

            // Дополнительное тестирование интерфейса IExtremeTransport
            Console.WriteLine("\n=== Testirovanie interfesa IExtremeTransport ===\n");

            IExtremeTransport[] extremeTransports = new IExtremeTransport[]
            {
                sportsCar,
                airplane
            };

            foreach (var transport in extremeTransports)
            {
                Console.WriteLine($"Transport: {(transport as Transport)?.Model}");
                Console.WriteLine($"Moget delat troki: {(transport.CanDoStunts ? "Да" : "Нет")}");
                Console.WriteLine($"Faktor riska: {transport.RiskFactor:F2}");
                transport.PerformStunt();
                Console.WriteLine();
            }
        }

        static void TestTransport(Transport transport)
        {
            Console.WriteLine($"tip: {transport.TransportType}");
            Console.WriteLine($"Model: {transport.Model}");
            Console.WriteLine($"Voditel: {transport.Pilot.Name} (navok: {transport.Pilot.DriverSkill:P0})");
            Console.WriteLine($"Max. skorost: {transport.MaxSpeed():F1} km/hc");
            Console.WriteLine($"Rashod topliva: {transport.FuelConsumption:F1} l/100km");

            transport.StartMoving();

            if (transport is IExtremeTransport extremeTransport)
            {
                Console.WriteLine($"Moget delat troki: {(extremeTransport.CanDoStunts ? "da" : "net")}");
                Console.WriteLine($"Faktor riska: {extremeTransport.RiskFactor:F2}");
                extremeTransport.PerformStunt();
            }

            Console.WriteLine(new string('-', 40));
            Console.WriteLine();
        }
    }
}