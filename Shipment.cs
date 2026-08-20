using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_OOP__02
{
    public abstract class Shipment 
    {
        public abstract partial class Shipments
        {
            public static int TotalShipmentsCreated = 0;
            static Shipments()
            {
                TotalShipmentsCreated = 0;
                Console.WriteLine("Shipment System Initialized");
            }
            
            public static int GetTotalShipmentsCreated()
            {
                return TotalShipmentsCreated;
            }
            public string TrackingCode { get; set; }
            public string Description { get; set; }
            public double Weight { get; set; }
            public decimal DeliveryFee { get; set; }
            public DeliveryAddress Destination { get; set; }

            public Shipments(
                string trackingCode,
                string description,
                double weight,
                decimal deliveryFee,
                DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;

                TotalShipmentsCreated++;
            }

        }
        public Shipment CopyShipment()
        {
            return new StandardShipment(TrackingCode, Description, Weight, DelivryFee, Destination);
        }
        public Shipment shallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        public Shipment DeepCopy()
        {
            return new StandardShipment(
                TrackingCode,
                Description,
                Weight,
                DelivryFee,
                new DeliveryAddress(
                    Destination.City,
                    Destination.Street,
                    Destination.BuildingNumber
                )
            );
        }


        private string trackingCode; 
        private string description;
        private decimal weight;
        private decimal deliveryFee;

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
                return deliveryFee;
            }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }
        public Shipment(string trackingCode)
        {
            this.trackingCode = "";
            description = "";
            weight = 1;
            deliveryFee = 50;

            TrackingCode = trackingCode;
            Description = "Unknown";
            weight = 1;
            deliveryFee = 50;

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
            this.deliveryFee = 50;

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

        public abstract  void PrintShipment();
        
        public abstract decimal EstimatedCost { get; }
        public string TrackingStatus { get; internal set; }
        public static object TotalShipmentsCreated { get; internal set; }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight  > 0)
            {
                Weight = newWeight;
            }
        }

        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0&& extraPackingWeight >= 0)
            {
                Weight =newWeight + extraPackingWeight;
            }
        }

        internal static object GetTotalShipmentsCreated()
        {
            throw new NotImplementedException();
        }

        internal object GetTrackingStatus()
        {
            throw new NotImplementedException();
        }

        internal void UpdateTrackingStatus(string v)
        {
            throw new NotImplementedException();
        }
    }   
}
