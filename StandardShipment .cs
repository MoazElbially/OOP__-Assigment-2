using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_OOP__02
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
        }
    }
}
