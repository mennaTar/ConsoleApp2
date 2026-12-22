namespace SmartDeliverySystem
{
    #region 8 - Extension Methods
    public static class ShipmentExtensions
    {
        // SH001 | Standard | 3 KG | In Transit
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus() == "Delivered";
        }
    }
    #endregion
}
