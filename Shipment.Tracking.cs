using System;

namespace Assignment_OOP_5
{
    internal abstract partial class Shipment
    {
        private string trackingStatus = "Pending";
        public string TrackingStatus
        {
            get { return trackingStatus; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingStatus = value;
            }
        }

        public virtual string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
