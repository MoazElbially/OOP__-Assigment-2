using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_OOP__02
{
    internal class ExbressShipment: Shipment , ITrackable, IInsurable
    {
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
        private decimal exstraFee;
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal ExstraFee
        {
            get
            {
                return exstraFee;
            }
            set
            {
                if (value >= 0)
                {
                    exstraFee = value;
                }

            }

        }

        public override decimal EstimatedCost
        {
            get
            {
                return DelivryFee + (Weight * 5) + ExstraFee;
            }
        }

        public ExbressShipment(string trackingCode,
              string description,
              decimal weight,
              decimal deliveryFee,
              DeliveryAddress destination,
              decimal extraFee)
              : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExstraFee = exstraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DelivryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}"); 
            Console.WriteLine($"Extra Fee: {ExstraFee} EGP");
        }
    }
}
