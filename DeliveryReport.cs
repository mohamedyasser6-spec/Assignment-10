using System;

namespace Assignment_OOP_5
{
    internal static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                if (shipment is StandardShipment)
                    Console.WriteLine($"Standard Shipment Insurance: {shipment.CalculateInsurance():F2} EGP");
                else if (shipment is ExpressShipment)
                    Console.WriteLine($"Express Shipment Insurance: {shipment.CalculateInsurance():F2} EGP");
                else if (shipment is InternationalShipment)
                    Console.WriteLine($"International Shipment Insurance: {shipment.CalculateInsurance():F2} EGP");
                else
                    Console.WriteLine($"Shipment Insurance: {shipment.CalculateInsurance():F2} EGP");
            }
        }
    }
}
