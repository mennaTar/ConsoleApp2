namespace SmartDeliverySystem
{
    // Part 2 of 2: tracking-related members
    public abstract partial class Shipment : ITrackable
    {
        #region 9 - Tracking Members
        private string _trackingStatus = "Pending";

        public string GetTrackingStatus() => _trackingStatus;

        public void UpdateTrackingStatus(string newStatus)
        {
            _trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);   // 10 - call the partial method
        }
        #endregion

        #region 10 - Partial Method (declaration)
        partial void OnTrackingStatusChanged(string newStatus);
        #endregion
    }
}
