using System;
using System.Collections.Generic;
using System.Text;

namespace CW2_SDCV41
{
    internal class Customer
    {
        //Properties store the customer's personal and booking-related details
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int MissedScore { get; set; }
        public string Notes { get; set; }

        //Customer sets the values when a new customer is created
        public Customer(int customerId, string name, string email, string address, string phoneNumber)
        {
            CustomerId = customerId;
            Name = name;
            Email = email;
            Address = address;
            PhoneNumber = phoneNumber;
            MissedScore = 0;
            Notes = "No notes.";
        }

        //Adds one missed score when a customer misses a test drive
        public void AddMissedScore()
        {
            if (MissedScore < 3)
            {
                MissedScore++;
            }

            if (MissedScore > 3)
            {
                Notes = "Customer cannot book further test drives due to missed booking score.";
            }
        }

        //Checks whether the customer can still book test drives
        public bool CanBookTestDrive()
        {
            return MissedScore < 3;
        }
    }
}