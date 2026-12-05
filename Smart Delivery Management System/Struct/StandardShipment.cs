using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace Smart_Delivery_Management_System.Struct
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {

        }

        public override void PrintShipment()
        {
            
            Console.WriteLine();
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            
            base.PrintShipment();
            Console.WriteLine("----------------------------------");
        }



    }
}
