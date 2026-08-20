using System;
using System.Collections.Generic;
using System.Text;

namespace Assigment_OOP__02
{
    public abstract partial class Shipments
    {
        public string TrackingStatus { get; private set; } = "In Transit";
        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }
        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);

        }
        partial void OnTrackingStatusChanged(string newStatus);

    }
}
