namespace SmartDeliverySystem
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string code, double weight, DeliveryAddress address, string status = "Pending")
            : base(code, "Standard", weight, address, status)
        {
            Console.WriteLine("Standard Shipment Created");
        }

        public override decimal EstimatedCost => (decimal)Weight * 10m;
    }


    public class ExpressShipment : Shipment
    {
        public ExpressShipment(string code, double weight, DeliveryAddress address, string status = "Pending")
            : base(code, "Express", weight, address, status)
        {
            Console.WriteLine("Express Shipment Created");
        }

        public override decimal EstimatedCost => (decimal)Weight * 20m + 50m;
    }

    public class InternationalShipment : Shipment, IInsurable
    {
        public decimal InsuranceValue { get; }

        public InternationalShipment(string code, double weight, DeliveryAddress address,
                                     decimal insuranceValue = 1000m, string status = "Pending")
            : base(code, "International", weight, address, status)
        {
            InsuranceValue = insuranceValue;
            Console.WriteLine("International Shipment Created");
        }

        public override decimal EstimatedCost => (decimal)Weight * 35m + 200m;

        public decimal CalculateInsurance() => InsuranceValue * 0.02m;
    }


}
