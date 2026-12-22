
namespace SmartDeliverySystem
{
    public interface ITrackable
    {
        string GetTrackingStatus();
        void UpdateTrackingStatus(string newStatus);
    }

    public interface IInsurable
    {
        decimal InsuranceValue { get; }
        decimal CalculateInsurance();
    }

}
