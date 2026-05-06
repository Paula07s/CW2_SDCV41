using System;
using System.Collections.Generic;
using System.Text;

namespace CW2_SDCV41
{
    internal class Vehicle
    {
        //Properties store the vehicle details used during bookings
        public int VehicleId { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string VehicleType { get; set; }
        public string Registration { get; set; }

        //Constructor sets the values when a new vehicle is created
        public Vehicle(int vehicleId, string make, string model, string vehicleType, string registration)
        {
            VehicleId = vehicleId;
            Make = make;
            Model = model;
            VehicleType = vehicleType;
            Registration = registration;
        }
    }
}
