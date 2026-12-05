using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Delivery_Management_System.Struct
{
    internal class ExpressShipment : Shipment
    {
        private decimal extrafee;

        public ExpressShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination, decimal extrafee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.ExtraFee = extrafee;
        }

        public decimal ExtraFee
        {
            get
            {
                return extrafee;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("invalid");

                }

                extrafee = value;

            }

        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            
            Console.WriteLine();
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            

            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight}");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee}");
            Console.WriteLine($"Extra Fee           : {ExtraFee}");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost}");
            Console.WriteLine();
            Console.WriteLine("----------------------------------");

        }
    }   
}
