using System;
using System.Collections.Generic;
using System.Text;

namespace CW2_SDCV41
{
    internal class TestDriveBooking
    {
        //Properties store the booking details and link customer, vehicle and staff records
        public int BookingID { get; set; }
        public Customer Customer { get; set; }
        public Vehicle Vehicle { get; set; }
        public Staff Staff { get; set; }
        public DateTime BookingDateTime { get; set; }
        public BookingStatus Status { get; set; }
        public object BookingId { get; internal set; }

        //Constructor sets the values when a new booking is created
        public TestDriveBooking(int bookingID, Customer customer, Vehicle vehicle, Staff staff, DateTime bookingDateTime, BookingStatus status)
        {
            BookingID = bookingID;
            Customer = customer;
            Vehicle = vehicle;
            Staff = staff;
            BookingDateTime = bookingDateTime;
            Status = status;
        }

        //Updates the booking status
        public void UpdateStatus(BookingStatus newStatus)
        {
            Status = newStatus;
        }
    }
}
