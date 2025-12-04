using System;

namespace BO
{
    public class Config
    {

        public int ManagerId { get; set; }

        /// <summary>Password used by the manager (optional in stage 1).</summary>
        public string ManagerPassword { get; set; } = string.Empty;

        /// <summary>Company headquarters full address.</summary>
        public string? CompanyAddress { get; set; }

        /// <summary>Latitude coordinate of the company address.</summary>
        public double? Latitude { get; set; }

        /// <summary>Longitude coordinate of the company address.</summary>
        public double? Longitude { get; set; }
        public double AvgSpeedCar { get; set; }
        public double AvgSpeedMoto { get; set; }
        public double AvgSpeedWalk { get; set; }
        public double AvgSpeedBike { get; set; }
        public TimeSpan MaxDeliveryTime { get; set; }
        public TimeSpan RiskTime { get; set; }
        public TimeSpan InactiveTime { get; set; }
        public double MaxRange { get; set;}







    }
}
