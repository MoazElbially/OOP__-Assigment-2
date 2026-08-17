using System.Diagnostics.Metrics;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
namespace Assigment_OOP__02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1
            #region Q1
            // a) What is the difference between a class and a struct?

            //The difference is that I will use the `class` when there are many variables,
            //while I will use the `struct` when there are few variables.

            // b) Why are classes more suitable than structs for large applications?

            //Classes are more suitable for large applications because they are reference types, support inheritance,
            //and are better for complex objects and relationships between objects.
            //They also avoid unnecessary copying of large amounts of data.
            #endregion

            #region Q2
            //a) Which class is the parent class?      //Shipment
            //b) Which class is the child class?       //ExpressShipment
            //c) What members are inherited by ExpressShipment?      //ExtraFee
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            // Inheritance promotes code reuse, reduces code duplication, and makes the code easier to maintain.

            #endregion

            #endregion

            #region Part 2
            Console.WriteLine("Enter Delivery Center Name:");
            string centerName = Console.ReadLine();

            DeliveryCenter center = new DeliveryCenter(centerName);

            Console.WriteLine("Standard Shipment");
            Console.Write("Tracking Code:  ");
            string standardTrackingCode = Console.ReadLine();
            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight =
                Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardFee =
                Convert.ToDecimal(Console.ReadLine());

            Console.Write("City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuilding =
                Convert.ToInt32(Console.ReadLine());

            DeliveryAddress standardAddress =
               new DeliveryAddress(
                   standardCity,
                   standardStreet,
                   standardBuilding);

            StandardShipment standardShipment =
                new StandardShipment(
                    standardTrackingCode,
                    standardDescription,
                    standardWeight,
                    standardFee,
                    standardAddress);

            Console.WriteLine(" Express Shipment ");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight =
                Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressFee =
                Convert.ToDecimal(Console.ReadLine());

            Console.Write("City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Street: ");
            string expressStreet = Console.ReadLine();
            Console.Write("Building Number: ");
            int expressBuilding =
                Convert.ToInt32(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee =
                Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress expressAddress =
                new DeliveryAddress(
                    expressCity,
                    expressStreet,
                    expressBuilding);

            ExbressShipment expressShipment =
                new ExbressShipment(
                    expressTrackingCode,
                    expressDescription,
                    expressWeight,
                    expressFee,
                    expressAddress,
                    extraFee);

            Console.WriteLine(" International Shipment ");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight =
                Convert.ToDecimal(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalFee =
                Convert.ToDecimal(Console.ReadLine());

            Console.Write("City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuilding =
                Convert.ToInt32(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee =
                Convert.ToDecimal(Console.ReadLine());

            DeliveryAddress internationalAddress =
                new DeliveryAddress(
                    internationalCity,
                    internationalStreet,
                    internationalBuilding);

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    internationalTrackingCode,
                    internationalDescription,
                    internationalWeight,
                    internationalFee,
                    internationalAddress,
                    destinationCountry,
                    customsFee);


            center.AddShaipment(standardShipment);
            center.AddShaipment(expressShipment);
            center.AddShaipment(internationalShipment);

            Console.WriteLine(" Shipments added successfully.");

            Console.WriteLine(" ALL SHIPMENTS ");

            center.PrintAllShipments();

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine();

            Shipment foundShipment = center[searchCode];

            if (foundShipment != null)
            {
                Console.WriteLine("\nShipment Found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine();

            bool removed = center.RemoveShaipment(removeCode);

            if (removed)
            {
                Console.WriteLine("Shipment removed successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine(" REMAINING SHIPMENTS ");

            center.PrintAllShipments();

            Driver driver = new Driver(1, "Ahmed Ali", "01012345678");
            DeliveryCenter center1 = new DeliveryCenter("Cairo Center");
            center1.Driver = driver;
            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            StandardShipment standard = new StandardShipment("SH-101", "Laptop", 3, 100, address1);
            DeliveryAddress address2 = new DeliveryAddress("Giza", "Pyramids Street", 20);
            ExbressShipment express = new ExbressShipment("SH-102", "Phone",2,100, address2,20);
            DeliveryAddress address3 = new DeliveryAddress("Alexandria", "Corniche Street", 10);
            InternationalShipment international = new InternationalShipment("SH-103", "Monitor", 5, 200, address3, "Germany", 15);
            center.AddShaipment(standard);
            center.AddShaipment(express);
            center.AddShaipment(international);
            Console.WriteLine(" All Shipments");
            center.PrintAllShipments();
            Console.WriteLine();
            Console.WriteLine(" Delivery Helper");

            DeliverHelper.PrintShipmentDetails(standard);
            DeliverHelper.PrintShipmentDetails(express);
            DeliverHelper.PrintShipmentDetails(international);
            Console.WriteLine();
            Console.WriteLine("Update Weight");
            standard.UpdateWeight(10);
            Console.WriteLine($"Standard Weight: {standard.Weight} KG");
            express.UpdateWeight(10, 2);
            Console.WriteLine($"Express Weight: {express.Weight} KG");
            Console.WriteLine();
            Console.WriteLine(" Mixed Shipment Array ");

            Shipment[] shipments =
            {
                standard,
                express,
                international
            };

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();

                Console.WriteLine();
            }
            Console.WriteLine();
            Console.WriteLine("Sealed Method");
            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH-104", "TV",8,300,
                    new DeliveryAddress("Cairo","Nasr City",2 ),"France", 30 );
            priority.GenerateCustomsReport();
            Console.WriteLine();
            Console.WriteLine("CompletedShipment is a sealed class.");
            Console.WriteLine("PriorityInternationalShipment uses a sealed override.");
            Console.ReadKey();
            center .PrintTrackingStatuses ();
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);
            ITrackable[] trackableShipments =
            {
                standard ,express , international
            }; 
            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()}");
            }

            #endregion


            #region  Assignment_03_OOPQ1
            //Overloading: Same method name, different parameters.
            //Overriding: Child class provides a new implementation of a parent virtual method.
            //Static Binding: Method call is resolved at compile time.
            //Dynamic Binding: Method call is resolved at runtime based on the actual object type.
            #endregion

            #region Assignment_03_OOPQ2
            //A)A sealed class prevents other classes from inheriting from it.
            //B)A sealed class prevents inheritance, while a sealed method prevents further overriding of that method.
            //D)No, it's not possible.
            //Because the purpose of sealed a method is to prevent any subsequent child class from modifying the implementation again.
            #endregion

            #region Assignment_04_OOPQ1
            // A: Abstraction is the process of hiding implementation details and showing only the essential features of an object.
            // B: Abstraction is one of the four pillars of OOP because it reduces complexity,
            // hides unnecessary implementation details, and defines a clear interface for how objects should be used.
            #endregion 

            #region Assignment_04_OOPQ2
            // A:An abstract class can contain fields, properties, constructors, and implemented or abstract methods.
            // An interface mainly defines a contract that a class must implement.
            // B: We choose an interface when we want to define a common behavior or
            // capability that can be implemented by different classes, even if they are not closely related.
            // C: No, a class cannot inherit from multiple abstract classes. However, a class can implement multiple interfaces.
            #endregion
        }
    }
}
