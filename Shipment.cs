namespace SmartDeliverySystem
{
    // Part 1 of 2: main members (see Shipment.Tracking.cs for tracking members)
    public abstract partial class Shipment
    {
        #region 4 - Static Field
        // One copy shared by ALL shipment objects
        public static int TotalShipmentsCreated;
        #endregion

        #region 5 - Static Constructor
        // Runs automatically once, before the first use of the class.
        // It is never called manually.
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
            Console.WriteLine();
        }
        #endregion

        #region Main Properties
        public string TrackingCode { get; }
        public string ShipmentType { get; }
        public double Weight { get; }
        public DeliveryAddress DeliveryAddress { get; set; }
        #endregion

        #region Constructor
        protected Shipment(string trackingCode, string shipmentType, double weight,
                           DeliveryAddress address, string initialStatus = "Pending")
        {
            TrackingCode = trackingCode;
            ShipmentType = shipmentType;
            Weight = weight;
            DeliveryAddress = address;
            _trackingStatus = initialStatus;   // private field from Shipment.Tracking.cs

            TotalShipmentsCreated++;           // 4 - increment on every creation
        }
        #endregion

        #region Existing Functionality (Assignment 04)
        public abstract decimal EstimatedCost { get; }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Shipment {TrackingCode} ({ShipmentType})");
            Console.WriteLine($"  Weight         : {Weight} KG");
            Console.WriteLine($"  Address        : {DeliveryAddress}");
            Console.WriteLine($"  Estimated Cost : {EstimatedCost:C}");
            Console.WriteLine($"  Tracking       : {GetTrackingStatus()}");
        }
        #endregion

        #region 1 - Object Copying
        // Returns an independent copy of the current shipment
        // (a real copy, not just another reference).
        public Shipment CopyShipment() => DeepCopy();
        #endregion

        #region 2 - Shallow Copy
        // New Shipment object, but DeliveryAddress is the SAME object.
        public Shipment ShallowCopy() => (Shipment)MemberwiseClone();
        #endregion

        #region 3 - Deep Copy
        // New Shipment AND a new DeliveryAddress.
        // Shipment is abstract, so "new Shipment" is not possible directly;
        // MemberwiseClone() creates the new object of the same runtime type
        // and we then replace its reference member with a fresh copy.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.DeliveryAddress = DeliveryAddress.Clone();
            return copy;
        }
        #endregion

        #region 6 - Static Method
        public static int GetTotalShipmentsCreated() => TotalShipmentsCreated;
        #endregion

        #region 10 - Partial Method (implementation)
        // Declared in Shipment.Tracking.cs, implemented here - same class.
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
        #endregion


    }
}
