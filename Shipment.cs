using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_OOP__02
{
    public  class   Shipment 
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal delivryFee;

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get
            {
                return description;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DelivryFee
        {
            get
            {
                return delivryFee;
            }
            private set
            {
                if (value > 0)
                    delivryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public virtual  decimal EstimatedCost
        {
            get
            {
                return DelivryFee + (Weight * 5);
            }
        }

        public Shipment(string trackingCode)
        {
            this.trackingCode = "";
            description = "";
            weight = 1;
            delivryFee = 50;

            TrackingCode = trackingCode;
            Description = "Unknown";
            weight = 1;
            delivryFee = 50;

            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        public Shipment(string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress deliveryAddress)
 
        {
            this.trackingCode = "";
            this.description = "";
            this .weight = 1;
            this.delivryFee = 50;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DelivryFee = deliveryFee;
            Destination = deliveryAddress ;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DelivryFee = newFee;
            }
        }
        
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DelivryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }   
}
