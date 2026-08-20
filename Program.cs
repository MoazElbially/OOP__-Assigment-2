using System.Diagnostics.Metrics;
using System.Drawing;
using System.Numerics;
using System.Reflection.Metadata;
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
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();
            Shipment shipment1 = new StandardShipment(
           "SH001",
           "Laptop",
           3,
           100,
           new DeliveryAddress("Cairo", "Nasr City", 10));
            Shipment shipment2 = shipment1;

            Console.WriteLine("Reference Assignment:");
            Console.WriteLine(shipment1 == shipment2);
            Console.WriteLine("\nReference Assignment Test:");

            shipment2.Description = "Updated Laptop";

            Console.WriteLine($"shipment1 Description: {shipment1.Description}");
            Console.WriteLine($"shipment2 Description: {shipment2.Description}");
            Shipment shallowCopy = shipment1.shallowCopy();

            Console.WriteLine("\nShallow Copy:");
            Console.WriteLine(shallowCopy == shipment1);
            Console.WriteLine("\nShallow Copy Address Test:");

            Console.WriteLine(shallowCopy.Destination.Equals(shipment1.Destination)); 
            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine("\nDeep Copy:");
            Console.WriteLine(deepCopy == shipment1);
            deepCopy.Destination = new DeliveryAddress("Giza", "Dokki", 20);

            Console.WriteLine("\nDeep Copy Address Test:");

            Console.WriteLine($"Original City: {shipment1.Destination.City}");

          

            Console.WriteLine($"Deep Copy City: {deepCopy.Destination.City}");


            Console.WriteLine("\nStatic Counter:");

            Console.WriteLine($"Total Shipments Created : {Shipment.TotalShipmentsCreated}");

            Console.WriteLine("\nStatic Constructor was executed automatically.");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine("\nTracking:");

            Console.WriteLine($"Current Status: {shipment1.GetTrackingStatus()}");

            

            shipment1.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine("\nExtension Methods:");

            Console.WriteLine(shipment1.GetSummary());



            Console.WriteLine($"Is Delivered: {shipment1.IsDelivered()}");

            shipment1.UpdateTrackingStatus("Delivered");

            Console.WriteLine(shipment1.GetSummary());



            Console.WriteLine($"Is Delivered: {shipment1.IsDelivered()}");

            DeliveryUtilities.PrintSeparator();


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

            #region Assignment_05_OOPQ1
            //a) Assigning one object variable to another copies the reference, so both variables refer to the same object.
            //b) No.Assigning one object variable to another does not create a new object.It only copies the reference.
            //c) Copying a reference means two variables point to the same object, while copying an object creates a new
            //object.A shallow copy creates a new object but may share referenced objects, while a deep copy creates
            //independent copies of referenced objects
            #endregion

            #region Assignment_05_OOPQ2
            //a) A Shallow Copy creates a new object but copies references of reference - type members.

            //b) A Deep Copy creates a new object and independent copies of its reference-type members.

            //c) In a Shallow Copy, reference-type members point to the same objects as the original.

            //d) In a Deep Copy, reference-type members are copied into new independent objects.

            //e) Deep Copy is safer when modifying a copied object should not affect the original object.
            #endregion

            #region Assignment_05_OOPQ3
            //a) A static field belongs to the class and is shared by all objects, while an instance field belongs to each individual object.

            //b) A static method belongs to the class and can be called without an object. It cannot directly access instance members.

            //c) A static constructor initializes static members.It is executed automatically once when the class is first used.

            //d) A static class contains static members and cannot be instantiated.
            #endregion

            #region Assignment_05_OOPQ4
            //a) An Extension Method allows us to add new methods to an existing class without modifying the original class.

            //b) The this keyword must be used in the first parameter.

            //c) An Extension Method must be declared inside a static class.

            //d) No.An Extension Method cannot directly access private members of the class it extends.
            #endregion

            #region Assignment_05_OOPQ5
            //a) A Partial Class allows one class to be divided into multiple files while still being treated as one class.

            //b) Developers split classes into multiple files to improve code organization, readability, and maintainability.

            //c) A Partial Method is a method declared in one part of a partial class and implemented in another part.

            //d) If a traditional partial void method has no implementation, its call has no effect and the compiler removes it.
            #endregion
        }
    }
}
