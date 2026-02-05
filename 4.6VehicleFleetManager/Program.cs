using System;
using System.Collections.Generic;
using static Vehicle;

public class Vehicle
{
    private string _make;
    private string _model;
    private int _year;
    private int _mileage;
    private int _lastServiceMileage;

    public string Make
    {
        get { return _make; }
        set { _make = value; }
    }

    public string Model
    {
        get { return _model; }
        set { _model = value; }
    }

    public int Year
    {
        get { return _year; }
        set { _year = value; }
    }

    public int Mileage
    {
        get { return _mileage; }
        set { _mileage = value; }
    }

    public int LastServiceMileage
    {
        get { return _lastServiceMileage; }
        set { _lastServiceMileage = value; }
    }

    public Vehicle()
    {
        _make = "";
        _model = "";
        _year = 0;
        _mileage = 0;
        _lastServiceMileage = 0;
    }

    public Vehicle(string make, string model, int year, int mileage, int lastServiceMileage)
    {
        _make = make;
        _model = model;
        _year = year;
        _mileage = mileage;
        _lastServiceMileage = lastServiceMileage;
    }

    public class VehicleManager
    {
        private List<Vehicle> _vehicles;

        public VehicleManager()
        {
            _vehicles = new List<Vehicle>();
        }

        public void AddVehicle(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
        }

        public void RemoveVehicle(Vehicle vehicle)
        {
            _vehicles.Remove(vehicle);
        }

        public int GetAverageMileage()
        {
            if (_vehicles.Count == 0) return 0;
            int totalMileage = 0;
            foreach (var vehicle in _vehicles)
            {
                totalMileage += vehicle.Mileage;
            }
            return totalMileage / _vehicles.Count;
        }

        public string DisplayAllVehicles()
        {
            string result = "";
            foreach (var vehicle in _vehicles)
            {
                result += $"{vehicle.Year} {vehicle.Make} {vehicle.Model}, Mileage: {vehicle.Mileage}, Last Service Mileage: {vehicle.LastServiceMileage}\n";
            }
            return result;
        }

        public string ServiceAllDue()
            {
            string result = "";
            foreach (var vehicle in _vehicles)
            {
                if (vehicle.Mileage - vehicle.LastServiceMileage >= 5000)
                {
                    vehicle.LastServiceMileage = vehicle.Mileage;
                    result += $"Serviced: {vehicle.Year} {vehicle.Make} {vehicle.Model}\n";
                }
            }
            return result;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        VehicleManager manager = new VehicleManager();
        bool x = true;

        while (x)
        {
            Console.WriteLine("\n=== Fleet Management Menu ===");
            Console.WriteLine("1. Add Vehicle");
            Console.WriteLine("2. Remove Vehicle");
            Console.WriteLine("3. Display Fleet");
            Console.WriteLine("4. Show Average Mileage");
            Console.WriteLine("5. Service Due Vehicles");
            Console.WriteLine("6. Exit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddVehicle(manager);
                    break;

                case "2":
                    RemoveVehicle(manager);
                    break;

                case "3":
                    Console.WriteLine("\nFleet:");
                    Console.WriteLine(manager.DisplayAllVehicles());
                    break;

                case "4":
                    Console.WriteLine($"Average Mileage: {manager.GetAverageMileage()}");
                    break;

                case "5":
                    Console.WriteLine("Servicing Vehicles Due:");
                    Console.WriteLine(manager.ServiceAllDue());
                    break;

                case "6":
                    x = false;
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }
    }

    static void AddVehicle(VehicleManager manager)
    {
        Console.Write("Make: ");
        string make = Console.ReadLine();

        Console.Write("Model: ");
        string model = Console.ReadLine();

        Console.Write("Year: ");
        int year = int.Parse(Console.ReadLine());

        Console.Write("Mileage: ");
        int mileage = int.Parse(Console.ReadLine());

        Console.Write("Last Service Mileage: ");
        int lastServiceMileage = int.Parse(Console.ReadLine());

        Vehicle vehicle = new Vehicle(make, model, year, mileage, lastServiceMileage);
        manager.AddVehicle(vehicle);

        Console.WriteLine("Vehicle added successfully.");
    }

    static void RemoveVehicle(VehicleManager manager)
    {
        Console.WriteLine("\nCurrent Fleet:");
        Console.WriteLine(manager.DisplayAllVehicles());

        Console.Write("Enter the make of the vehicle to remove: ");
        string make = Console.ReadLine();

        Console.Write("Enter the model of the vehicle to remove: ");
        string model = Console.ReadLine();

        Vehicle vehicleToRemove = null;

        foreach (var vehicle in typeof(VehicleManager)
                 .GetField("_vehicles", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                 .GetValue(manager) as System.Collections.Generic.List<Vehicle>)
        {
            if (vehicle.Make == make && vehicle.Model == model)
            {
                vehicleToRemove = vehicle;
                break;
            }
        }

        if (vehicleToRemove != null)
        {
            manager.RemoveVehicle(vehicleToRemove);
            Console.WriteLine("Vehicle removed successfully.");
        }
        else
        {
            Console.WriteLine("Vehicle not found.");
        }
    }
}
