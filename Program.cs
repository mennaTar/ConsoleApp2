using System.Reflection;

namespace SmartDeliverySystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 7 - Static Class (title)
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();
            #endregion

            #region 5 + 6 - Static Constructor (runs automatically on first access)
            // First access to Shipment => static constructor runs by itself.
            Console.WriteLine($"Total Shipments Before Creation : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion

            #region 4 - Static Field (creating shipments + counter)
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();

            Shipment shipment1 = new StandardShipment("SH001", 3, new DeliveryAddress("Cairo", "Tahrir St"), "In Transit");
            Shipment shipment2 = new ExpressShipment("SH002", 2, new DeliveryAddress("Cairo", "Nasr City St"), "Out For Delivery");
            Shipment shipment3 = new InternationalShipment("SH003", 8, new DeliveryAddress("Alexandria", "Corniche St"), 5000m, "Delivered");

            DeliveryCenter center = new DeliveryCenter();
            center.AddShipment(shipment1);
            center.AddShipment(shipment2);
            center.AddShipment(shipment3);
            Console.WriteLine();
            #endregion

            #region 6 - Static Method (no Shipment object needed)
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion

            #region 1 - Object Copying
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            Shipment assigned = shipment1;   // reference assignment - NO new object
            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {assigned.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, assigned)}");
            Console.WriteLine();

            Shipment realCopy = shipment1.CopyShipment();   // a real copy
            Console.WriteLine($"Copied Shipment    : {realCopy.TrackingCode}");
            Console.WriteLine($"Same Object (CopyShipment) : {ReferenceEquals(shipment1, realCopy)}");
            Console.WriteLine();
            #endregion

            #region 2 - Shallow Copy
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment shallow = shipment1.ShallowCopy();
            Console.WriteLine($"Same Shipment Object        : {ReferenceEquals(shipment1, shallow)}");
            Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.DeliveryAddress.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallow.DeliveryAddress.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.DeliveryAddress.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.DeliveryAddress, shallow.DeliveryAddress)}");
            Console.WriteLine();
            #endregion

            #region 3 - Deep Copy
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine();

            Shipment deep = shipment2.DeepCopy();
            Console.WriteLine($"Same Shipment Object        : {ReferenceEquals(shipment2, deep)}");
            Console.WriteLine($"Original Shipment Address : {shipment2.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.DeliveryAddress.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deep.DeliveryAddress.City = "Giza";
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment2.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.DeliveryAddress.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment2.DeliveryAddress, deep.DeliveryAddress)}");
            Console.WriteLine();
            #endregion

            #region 8 - Extension Methods
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{shipment1.TrackingCode} Is Delivered : {shipment1.IsDelivered()}");
            Console.WriteLine($"{shipment3.TrackingCode} Is Delivered : {shipment3.IsDelivered()}");
            Console.WriteLine();
            #endregion

            #region 9 - Partial Shipment Class (Tracking Status)
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();

            // GetTrackingStatus / UpdateTrackingStatus live in Shipment.Tracking.cs
            shipment1.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();
            #endregion

            #region 7 - Static Class (Static Utilities)
            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            #endregion

            #region 10 - Partial Method
            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();

            shipment2.UpdateTrackingStatus("Delivered");

            // Prove declaration + implementation belong to the same class
            MethodInfo hook = typeof(Shipment).GetMethod("OnTrackingStatusChanged",
                BindingFlags.NonPublic | BindingFlags.Instance);
            Console.WriteLine($"OnTrackingStatusChanged belongs to class : {hook?.DeclaringType?.Name}");
            Console.WriteLine("(declared in Shipment.Tracking.cs, implemented in Shipment.cs)");
            Console.WriteLine();
            #endregion

            #region Assignment 04 functionality still works
            DeliveryUtilities.PrintSystemTitle("Delivery Center Shipments");
            Console.WriteLine();
            center.PrintAllShipments();
            Console.WriteLine();
            #endregion

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}
