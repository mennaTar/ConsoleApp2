namespace SmartDeliverySystem
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }

        public DeliveryAddress(string city, string street)
        {
            City = city;
            Street = street;
        }

        // Used by Shipment.DeepCopy() to create an independent address
        public DeliveryAddress Clone() => new DeliveryAddress(City, Street);

        public override string ToString() => $"{Street}, {City}";
    }
}
