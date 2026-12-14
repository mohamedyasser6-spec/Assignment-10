using System;

namespace Assignment_OOP_5
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            if (shipment == null)
                return string.Empty;

            string shipmentType = "Shipment";
            if (shipment is PriorityInternationalShipment)
                shipmentType = "Priority International";
            else if (shipment is InternationalShipment)
                shipmentType = "International";
            else if (shipment is ExpressShipment)
                shipmentType = "Express";
            else if (shipment is StandardShipment)
                shipmentType = "Standard";

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            if (shipment == null)
                return false;

            return shipment.TrackingStatus == "Delivered";
        }
    }
}
