namespace Assignment7
{
    #region Part 01 - Theoretical Questions

    /*
    Question 1 - Overloading, Overriding, and Binding

    A) What is the difference between Method Overloading and Method Overriding?

    Answer:
    Method Overloading means having methods with the same name but different
    parameters. The compiler chooses the correct method at compile time.
    Method Overriding means changing the implementation of an inherited
    virtual method in a child class using override.
    The actual object type decides which implementation runs at runtime.

    B) What is the difference between Static Binding and Dynamic Binding?

    Answer:
    Static Binding happens at compile time based on the declared types
    and arguments. Dynamic Binding happens at runtime based on the actual
    object type when calling an overridden virtual member.
    */

    /*
    Question 2 - Sealed Classes and Methods

    A) What is the purpose of the sealed keyword when applied to a class?

    Answer:
    It prevents other classes from inheriting from that class.

    B) What is the difference between a sealed class and a sealed method?

    Answer:
    A sealed class cannot be inherited.
    A sealed override method cannot be overridden again, but its class
    can still be inherited if the class itself is not sealed.

    C) Can a sealed method be overridden? Why?

    Answer:
    No. A sealed override prevents derived classes from overriding that
    method again. Trying to override it causes a compile-time error.
    */

    #endregion

    #region DeliveryAddress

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

    #region Question 1 - Shipment and UpdateWeight

    public class Shipment
    {
        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be null or whitespace");

                _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
        }

        public Shipment(string trackingCode, string description,
                        decimal weight, decimal deliveryFee,
                        DeliveryAddress? destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    #endregion

    #region Questions 2, 3 and 4 - Shipment Types

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description,
                                decimal weight, decimal deliveryFee,
                                DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description,
                               decimal weight, decimal deliveryFee,
                               DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get { return base.EstimatedCost + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description,
                                      decimal weight, decimal deliveryFee,
                                      DeliveryAddress destination,
                                      string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode}, {DestinationCountry}, {CustomsFee} EGP");
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }

    #endregion

    #region Question 5 - Driver

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    #endregion

    #region Question 6 - DeliveryCenter

    public class DeliveryCenter
    {
        private Shipment?[] _shipments;
        public string CenterName { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment?[20];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    Shipment? shipment = _shipments[i];
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\nDelivery Center: {CenterName}");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.FullName}");

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("-------------------------");
                }
            }
        }
    }

    #endregion

    #region Question 7 - DeliveryHelper

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    #endregion

    #region Question 8 - Sealed Class

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description,
                                 decimal weight, decimal deliveryFee,
                                 DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            base.PrintShipment();
        }
    }

    // class NewShipment : CompletedShipment { }
    // Compile-time error: CompletedShipment is sealed.

    #endregion

    #region Question 9 - Sealed Method

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description,
                                             decimal weight, decimal deliveryFee,
                                             DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee,
                   destination, destinationCountry, customsFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Priority Shipment");
            base.PrintShipment();
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            base.GenerateCustomsReport();
        }
    }

    // A class can inherit PriorityInternationalShipment, but it cannot
    // override GenerateCustomsReport() again because it is sealed.

    #endregion

    #region Class Relationships

    // Inheritance: StandardShipment, ExpressShipment and InternationalShipment IS-A Shipment.
    // Aggregation: Driver is created outside DeliveryCenter and assigned to it.
    // Composition: Shipment owns its DeliveryAddress value (struct).
    // The address is stored by value, not as a shared address object.

    #endregion

    #region Question 10 - Main

    internal class Program
    {
        static void Main(string[] args)
        {
            string centerName;
            do
            {
                Console.Write("Enter Delivery Center Name: ");
                centerName = Console.ReadLine() ?? "";
            } while (string.IsNullOrWhiteSpace(centerName));

            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter(centerName);
            center.Driver = driver;

            Shipment[] shipments = new Shipment[3];

            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                    Console.WriteLine("\nEnter Standard Shipment Data");
                else if (i == 1)
                    Console.WriteLine("\nEnter Express Shipment Data");
                else
                    Console.WriteLine("\nEnter International Shipment Data");

                string trackingCode, description, city, street;
                decimal weight, deliveryFee;
                int buildingNumber;
                bool isValid;

                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(trackingCode));

                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(description));

                do
                {
                    Console.Write("Weight: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out weight);
                } while (!isValid || weight <= 0);

                do
                {
                    Console.Write("Delivery Fee: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                } while (!isValid || deliveryFee <= 0);

                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(city));

                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(street));

                do
                {
                    Console.Write("Building Number: ");
                    isValid = int.TryParse(Console.ReadLine(), out buildingNumber);
                } while (!isValid || buildingNumber <= 0);

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment;

                if (i == 0)
                {
                    shipment = new StandardShipment(trackingCode, description,
                                                   weight, deliveryFee, address);
                }
                else if (i == 1)
                {
                    decimal extraFee;
                    do
                    {
                        Console.Write("Extra Fee: ");
                        isValid = decimal.TryParse(Console.ReadLine(), out extraFee);
                    } while (!isValid || extraFee < 0);

                    shipment = new ExpressShipment(trackingCode, description,
                                                  weight, deliveryFee, address, extraFee);
                }
                else
                {
                    string country;
                    decimal customsFee;
                    do
                    {
                        Console.Write("Destination Country: ");
                        country = Console.ReadLine() ?? "";
                    } while (string.IsNullOrWhiteSpace(country));

                    do
                    {
                        Console.Write("Customs Fee: ");
                        isValid = decimal.TryParse(Console.ReadLine(), out customsFee);
                    } while (!isValid || customsFee < 0);

                    shipment = new InternationalShipment(trackingCode, description,
                                weight, deliveryFee, address, country, customsFee);
                }

                shipments[i] = shipment;

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment Added Successfully.");
                else
                    Console.WriteLine("Shipment could not be added.");
            }

            #region Print All Shipments

            center.PrintAllShipments();

            #endregion

            #region DeliveryHelper

            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            for (int i = 0; i < shipments.Length; i++)
            {
                DeliveryHelper.PrintShipmentDetails(shipments[i]);
                Console.WriteLine("-------------------------");
            }

            #endregion

            #region Method Overloading

            Console.WriteLine("\nUpdating Weight...");
            Console.WriteLine($"Original Weight: {shipments[0].Weight} KG");

            shipments[0].UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {shipments[0].Weight} KG");

            shipments[0].UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {shipments[0].Weight} KG");

            #endregion

            #region Dynamic Binding Using Shipment Array

            Console.WriteLine("\nPrinting Using Shipment[]...");
            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine("-------------------------");
            }

            #endregion

            #region Sealed Class and Sealed Method

            CompletedShipment completed = new CompletedShipment(
                "SH004", "Book", 1, 50, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            completed.PrintShipment();

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Camera", 2, 100,
                new DeliveryAddress("Berlin", "Main Street", 10), "Germany", 50);
            priority.GenerateCustomsReport();

            #endregion

            #region Search and Remove (Previous Assignment)

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment? foundShipment = center[searchCode];

            if (foundShipment != null)
                foundShipment.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\nRemaining Shipments");
            center.PrintAllShipments();

            #endregion

            #region Struct Copy Test

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress address2 = address1;
            address2.Street = "Makram Ebeid Street";
            address2.BuildingNumber = 20;

            Console.WriteLine("\nStruct Copy Test");
            Console.WriteLine($"Original Address: {address1.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {address2.GetFullAddress()}");

            #endregion
        }
    }

    #endregion
}
