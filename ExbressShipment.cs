using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_OOP__02
{
    internal class ExbressShipment: Shipment
    {
        private decimal exstraFee;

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
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExstraFee} EGP");
        }
    }
}
