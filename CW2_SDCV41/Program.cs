using System;

namespace CW2_SDCV41
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Mitch's Motors Test Drive Booking System";

            BookingManager bookingManager = new BookingManager();
            bookingManager.Run();
        }
    }
}