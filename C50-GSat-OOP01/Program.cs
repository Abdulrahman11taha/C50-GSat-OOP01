using Microsoft.VisualBasic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Diagnostics.Metrics;
using System.Drawing;
using System.Net;
using System.Numerics;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Threading.Channels;
using System.Timers;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_OOP01
{
    #region Part02 Question 1
    //User Story: You are building a simple Smart Delivery Management System for a delivery company.The system
    //man-ages shipment data, delivery addresses, prices, and shipment searching.Build it as a Console Application that
    //reads data from the user and prints shipment information.
    //What you need to build : 
    //1. Create a DeliveryAddress struct with :
    //• City of type string. 
    //• Street of type string. 
    //• BuildingNumber of type int. 
    //• A constructor that initializes all fields.
    //• A GetFullAddress() method that returns the complete address as one string. 
    //Create one DeliveryAddress value, copy it into a second variable, modify the copy, and print both values to prove that
    //the original did not change.
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }
    #endregion

    #region Part02 Question 2,3,4
    //    2.Ceate a Shipment struct
    //The struct should contain the following private fields: 
    //● TrackingCode 
    //● Description 
    //● Weight 
    //● DeliveryFee
    //It should also contain a public property: 
    //● Destination(DeliveryAddress)
    //Apply proper encapsulation using public properties with the following validation rules: 
    //● TrackingCode cannot be null, empty, or whitespace.
    //● Description cannot be null, empty, or whitespace. 
    //● Weight must be greater than 0. 
    //● DeliveryFee must be greater than 0. 
    //● If an invalid value is assigned, keep the previous valid value.
    //Add the following properties: 
    //● TrackingCode: read-only from outside the struct. 
    //● Description: read/write property with validation.
    //● Weight: read/write property with validation. 
    //● DeliveryFee: public getter and private setter.
    //● Destination: public read/write property.
    //● EstimatedCost: a calculated property that returns: DeliveryFee + (Weight × 5)
    //The EstimatedCost value must be calculated when requested and must not be stored in a separate field
    //    2. Add constructor overloading to Shipment: 
    //• The first constructor receives only trackingCode.
    //• The first constructor uses default values: Description = "Unknown", Weight = 1, DeliveryFee = 50, and a 
    //default destination.
    //• The second constructor receives trackingCode, description, weight, deliveryFee, and destination. 
    //• Each constructor must initialize the object with valid data.
    //    3. Add the following methods to Shipment: 
    //• UpdateDeliveryFee(decimal newFee) : updates the fee only when newFee is greater than 0. 
    //• PrintShipment() : prints all shipment information, including the estimated cost.

    public struct Shipment
    {
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5); }
        }

        public Shipment(string trackingCode)
        {
            _trackingCode = "DEFAULT-000";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);

            TrackingCode = trackingCode;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        {
            _trackingCode = "DEFAULT-000";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;
            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"---Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
    #endregion

    #region Part02 Question 5
    //    5. Create a DeliveryCenter struct
    //Note : For this assignment, implement DeliveryCenter as a struct. In the next assignment, after
    //learning Classes and Inheritance, you will refactor it into a class. 
    //The DeliveryCenter struct should store up to 10 shipments using a private Shipment[] array.
    //Add an integer indexer: 
    //● Returns the shipment at the given position.
    //● Allows replacing a shipment. 
    //● If the index is invalid, the getter returns default. 
    //● If the index is invalid while setting, do nothing.
    //Add a string indexer: 
    //● Returns the first shipment with the matching tracking code.
    //● Returns default if no matching shipment is found.
    //Add Method named AddShipment: 
    //● Adds the shipment to the first available position. 
    //● Returns true if the shipment was added successfully.
    //● Returns false if the delivery center is full
    public struct DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public DeliveryCenter(int capacity = 10)
        {
            _shipments = new Shipment[capacity];
            _count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (_shipments != null && index >= 0 && index < _count)
                {
                    return _shipments[index];
                }
                return default;
            }
            set
            {
                if (_shipments != null && index >= 0 && index < _count)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (_shipments != null)
                {
                    for (int i = 0; i < _count; i++)
                    {
                        if (_shipments[i].TrackingCode == trackingCode)
                        {
                            return _shipments[i];
                        }
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (_shipments == null)
            {
                _shipments = new Shipment[10];
            }

            if (_count < _shipments.Length)
            {
                _shipments[_count] = shipment;
                _count++;
                return true;
            }
            return false;
        }
    }

    #endregion

   

    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //Question 1:
            //a)  What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            // DeliveryAddress is a struct (Value Type), so copying it makes a separate copy in memory.
            //   If we change the copy, the original one stays the same.
            // b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //  Customer is a class (Reference Type), so copying it just copies the reference to the same object. 
            //   If we change one, the other changes too.
            #endregion

            #region Question 2
            // a) Identify at least three problems with this design from an encapsulation perspective. 

            //1. No validation: anyone can enter invalid data like negative weight or empty description.
            //2. No control: external code can change the fields directly at any time.
            //3. Hard to update later: if we add rules later, we might break the existing code.

            // b) How can private fields and public properties improve this design?

            //Private fields hide the data, and public properties work as a gate to validate the input
            //before saving it(e.g., making sure weight > 0) or make some fields read-only.
            #endregion

            #region Part02 Question 6
            //    6. In Main, build a Console Application that does the following: 
            //a) a.Create a DeliveryCenter.
            //b) b.Read data for three shipments from the user.
            //c) c.Create each Shipment and add it to the DeliveryCenter.
            //d) d.Print the three shipments using the integer indexer.
            //e) e.Ask the user to enter a tracking code.
            //f) f.Search for the shipment using the string indexer.
            //g) g.Print the shipment if found; otherwise print:Shipment not found.
            //h) Demonstrate the DeliveryAddress struct copy behavior.

            DeliveryCenter center = new DeliveryCenter(10);

            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"\nEnter Shipment {i} Data");

                Console.Write("Tracking Code: ");
                string? code = Console.ReadLine();

                Console.Write("Description: ");
                string? desc = Console.ReadLine();

                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string? city = Console.ReadLine();

                Console.Write("Street: ");
                string? street = Console.ReadLine();

                Console.Write("Building Number: ");
                int buildingNum = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNum);
                Shipment newShipment = new Shipment(code, desc, weight, fee, address);

                if (center.AddShipment(newShipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("Delivery center is full!");
                }
            }

            Console.WriteLine("\n--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];
            if (!string.IsNullOrEmpty(foundShipment.TrackingCode))
            {
                Console.WriteLine($"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n--- Struct Copy Test ---");
            DeliveryAddress originalAddress = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.BuildingNumber = 20;
            copiedAddress.Street = "Makram Ebeid Street";

            Console.WriteLine($"Original Address: {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copiedAddress.GetFullAddress()}");
            #endregion


        }
    }
}
