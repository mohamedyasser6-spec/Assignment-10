using System;

namespace Assignment_OOP_5
{
    internal class Driver
    {
        private int driverId;
        public int DriverId
        {
            get { return driverId; }
            set
            {
                if (value > 0)
                    driverId = value;
            }
        }

        private string fullName = "Unknown";
        public string FullName
        {
            get { return fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    fullName = value;
            }
        }

        private string phoneNumber = "Unknown";
        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    phoneNumber = value;
            }
        }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }
}
