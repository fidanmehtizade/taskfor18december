using System;
abstract class Shape
{
    public string Name { get; set; }
    public Shape(string name)
    {
        Name = name;
    }

    public abstract double Area();

    public void Describe()
    {
        Console.WriteLine($"{Name} has an area of {GetArea():F2}");
    }
}

class Circle : Shape
{
    public double Radius { get; set; }
    public Circle(string name, double radius) : base(name)
    {
        Radius = radius;
    }
    public override double Area()
    {
        return Math.PI * Radius * Radius;
    }
}

class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(string name, double width, double height) : base(name)
    {
        Width = width;
        Height = height;
    }
    public Rectangle(double width, double height) : base("Rectangle")
    {
        Width = width;
        Height = height;
    }

    public override double GetArea()
    {
        return Width * Height;
    }
}


class Program
{
    static void Main()
    {
        Shape[] shapes =
        {
            new Circle(3),
            new Rectangle(4, 5)
        };
        foreach (Shape shape in shapes)
        {
            shape.Describe();
        }
    }
}


using System;

class Vehicle
{
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public int Year { get; private set; }
    public double MileageKm { get; private set; }
    public bool IsRunning { get; private set; }

    public Vehicle(string brand, string model, int year)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Brand cannot be empty.");
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty.");
        if (year < 1886)
            throw new ArgumentException("Year cannot be less than 1886.");

        Brand = brand;
        Model = model;
        Year = year;
        MileageKm = 0;
        IsRunning = false;
    }

    public void StartEngine()
    {
        IsRunning = true;
        Console.WriteLine($"{Brand} {Model}: engine started.");
    }

    public void StopEngine()
    {
        IsRunning = false;
        Console.WriteLine($"{Brand} {Model}: engine stopped.");
    }

    protected void CheckCanDrive(double km)
    {
        if (km <= 0)
            throw new ArgumentException("Distance must be greater than 0.");
        if (!IsRunning)
            throw new InvalidOperationException("Engine must be running to drive.");
    }

    public virtual void Drive(double km)
    {
        CheckCanDrive(km);
        MileageKm += km;
        Console.WriteLine($"{Brand} {Model}: drove {km} km.");
    }

    public virtual void VehicleInfo()
    {
        Console.WriteLine($"Type: {GetType().Name}");
        Console.WriteLine($"Brand: {Brand}");
        Console.WriteLine($"Model: {Model}");
        Console.WriteLine($"Year: {Year}");
        Console.WriteLine($"Mileage: {MileageKm} km");
        Console.WriteLine($"Running: {(IsRunning ? "Yes" : "No")}");
    }
}

class Car : Vehicle
{
    public double FuelCapacityLiters { get; private set; }
    public double FuelLiters { get; private set; }
    public double FuelConsumptionPer100Km { get; private set; }

    public Car(string brand, string model, int year,
               double fuelCapacityLiters, double fuelConsumptionPer100Km, double initialFuelLiters)
        : base(brand, model, year)
    {
        if (fuelCapacityLiters <= 0)
            throw new ArgumentException("Fuel capacity must be greater than 0.");
        if (fuelConsumptionPer100Km <= 0)
            throw new ArgumentException("Fuel consumption must be greater than 0.");
        if (initialFuelLiters < 0 || initialFuelLiters > fuelCapacityLiters)
            throw new ArgumentException("Initial fuel must be between 0 and fuel capacity.");

        FuelCapacityLiters = fuelCapacityLiters;
        FuelConsumptionPer100Km = fuelConsumptionPer100Km;
        FuelLiters = initialFuelLiters;
    }

    public void Refuel(double liters)
    {
        if (liters <= 0)
            throw new ArgumentException("Liters must be greater than 0.");
        if (FuelLiters + liters > FuelCapacityLiters)
            throw new InvalidOperationException("Fuel tank capacity exceeded.");

        FuelLiters += liters;
        Console.WriteLine($"{Brand} {Model}: refueled {liters}L.");
    }

    public override void Drive(double km)
    {
        CheckCanDrive(km);

        double requiredLiters = (km / 100.0) * FuelConsumptionPer100Km;
        if (FuelLiters < requiredLiters)
            throw new InvalidOperationException($"Not enough fuel. Required: {requiredLiters:F1}L, available: {FuelLiters:F1}L.");

        FuelLiters -= requiredLiters;
        base.Drive(km);
    }

    public override void VehicleInfo()
    {
        base.VehicleInfo();
        Console.WriteLine($"Fuel: {FuelLiters:F1}L / {FuelCapacityLiters:F1}L");
    }
}

class ElectricCar : Vehicle
{
    public double BatteryCapacityKWh { get; private set; }
    public double BatteryKWh { get; private set; }
    public double ConsumptionKWhPer100Km { get; private set; }

    public ElectricCar(string brand, string model, int year,
                       double batteryCapacityKWh, double consumptionKWhPer100Km, double initialBatteryKWh)
        : base(brand, model, year)
    {
        if (batteryCapacityKWh <= 0)
            throw new ArgumentException("Battery capacity must be greater than 0.");
        if (consumptionKWhPer100Km <= 0)
            throw new ArgumentException("Energy consumption must be greater than 0.");
        if (initialBatteryKWh < 0 || initialBatteryKWh > batteryCapacityKWh)
            throw new ArgumentException("Initial battery must be between 0 and battery capacity.");

        BatteryCapacityKWh = batteryCapacityKWh;
        ConsumptionKWhPer100Km = consumptionKWhPer100Km;
        BatteryKWh = initialBatteryKWh;
    }

    public void Charge(double kwh)
    {
        if (kwh <= 0)
            throw new ArgumentException("kWh must be greater than 0.");
        if (BatteryKWh + kwh > BatteryCapacityKWh)
            throw new InvalidOperationException("Battery capacity exceeded.");

        BatteryKWh += kwh;
        Console.WriteLine($"{Brand} {Model}: charged {kwh}kWh.");
    }

    public override void Drive(double km)
    {
        CheckCanDrive(km);

        double requiredKWh = (km / 100.0) * ConsumptionKWhPer100Km;
        if (BatteryKWh < requiredKWh)
            throw new InvalidOperationException($"Not enough battery. Required: {requiredKWh:F1}kWh, available: {BatteryKWh:F1}kWh.");

        BatteryKWh -= requiredKWh;
        base.Drive(km);
    }

    public override void VehicleInfo()
    {
        base.VehicleInfo();
        Console.WriteLine($"Battery: {BatteryKWh:F1}kWh / {BatteryCapacityKWh:F1}kWh");
    }
}

class Program
{
    static void Main()
    {
        try
        {
            Car car = new Car("Toyota", "Corolla", 2018, 50, 7.5, 20);
            car.VehicleInfo();
            Console.WriteLine();

            car.StartEngine();
            car.Drive(100);
            car.Refuel(10);
            car.StopEngine();
            car.VehicleInfo();
            Console.WriteLine();

            Vehicle v = new ElectricCar("Tesla", "Model 3", 2022, 60, 15, 30);
            v.StartEngine();
            v.Drive(120);

            if (v is ElectricCar electricCar)
                electricCar.Charge(20);

            v.StopEngine();
            v.VehicleInfo();
            Console.WriteLine();

            Vehicle[] vehicles = { car, v };
            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.StartEngine();
                vehicle.Drive(50);
                vehicle.VehicleInfo();
                Console.WriteLine();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        Console.WriteLine("--- Error tests ---");

        try { new Car("Ford", "Model T", 1800, 40, 8, 10); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        try { new Car("BMW", "X5", 2020, 60, 9, 70); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        try { new ElectricCar("Nissan", "Leaf", 2019, 40, 0, 20); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        Car testCar = new Car("Honda", "Civic", 2015, 40, 6, 5);

        try { testCar.Drive(10); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        testCar.StartEngine();

        try { testCar.Drive(-5); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        try { testCar.Drive(500); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        try { testCar.Refuel(0); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        try { testCar.Refuel(100); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        ElectricCar testEv = new ElectricCar("Hyundai", "Ioniq", 2021, 50, 14, 45);

        try { testEv.Charge(10); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }

        try { testEv.Charge(-3); }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }
}