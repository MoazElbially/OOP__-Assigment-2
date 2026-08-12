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









            #endregion

        }
    }
}
