namespace SmartDeliverySystem
{
    public class DeliveryCenter
    {
        private readonly List<Shipment> _shipments = new();

        public void AddShipment(Shipment shipment) => _shipments.Add(shipment);

        public void PrintAllShipments()
        {
            foreach (Shipment s in _shipments)
                s.PrintShipment();
        }
    }
}
