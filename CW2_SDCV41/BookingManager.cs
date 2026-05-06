using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace CW2_SDCV41
{
    internal class BookingManager
    {
        //Lists used to store the main system records while the program is running
        private readonly List<Customer> customers = new List<Customer>();
        private readonly List<Vehicle> vehicles = new List<Vehicle>();
        private readonly List<Staff> staffMembers = new List<Staff>();
        private readonly List<TestDriveBooking> bookings = new List<TestDriveBooking>();

        //ID counters used to give each new record a unique ID
        private int nextCustomerId = 1;
        private int nextVehicleId = 1;
        private int nextStaffId = 1;
        private int nextBookingId = 1;

        //Constructor runs when BookingManager is created
        public BookingManager()
        {
            SeedData();
        }

        //Adds sample data so the system can be tested straight away
        private void SeedData()
        {
            customers.Add(new Customer(nextCustomerId++, "Tiffany Meyers", "tiffany@email.com", "12 Wilfred Road, Taunton", "07123456789"));
            customers.Add(new Customer(nextCustomerId++, "Ben Durham", "ben@email.com", "3 Haydon Road, Taunton", "07987654321"));

            vehicles.Add(new Vehicle(nextVehicleId++, "Alfa Romeo", "Giulietta", "Hatchback", "AB24 EFG"));
            vehicles.Add(new Vehicle(nextVehicleId++, "BMW", "5 Series", "Saloon", "HE18 JFG"));
            vehicles.Add(new Vehicle(nextVehicleId++, "Jaguar", "F-Type", "Coupe", "JK56 HGF"));

            staffMembers.Add(new Staff(nextStaffId++, "Alice Johnson", "Sales Manager"));
            staffMembers.Add(new Staff(nextStaffId++, "Sam Wilson", "Sales Assistant"));
        }

        //Main program loop that displays the menu until the user chooses to exit
        public void Run()
        {
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("Mitch's Motors Test Drive Booking System");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Add Vehicle");
                Console.WriteLine("3. Add Staff Member");
                Console.WriteLine("4. Create Test Drive Booking");
                Console.WriteLine("5. View All Bookings");
                Console.WriteLine("6. Search Customers By Name");
                Console.WriteLine("7. Search Vehicles By Model");
                Console.WriteLine("8. Update Booking Status");
                Console.WriteLine("9. View Customers");
                Console.WriteLine("10. View Vehicles");
                Console.WriteLine("0. Exit");
                Console.WriteLine("=========================================");
                Console.Write("Please select an option: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        AddCustomer();
                        break;
                    case "2":
                        AddVehicle();
                        break;
                    case "3":
                        AddStaffMember();
                        break;
                    case "4":
                        CreateBooking();
                        break;
                    case "5":
                        ViewBookings();
                        break;
                    case "6":
                        SearchCustomers();
                        break;
                    case "7":
                        SearchVehicles();
                        break;
                    case "8":
                        UpdateBookingStatus();
                        break;
                    case "9":
                        ViewCustomers();
                        break;
                    case "10":
                        ViewVehicles();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Exiting the system. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        //Allows staff to add a new customer record
        private void AddCustomer()
        {
            Console.Clear();
            Console.WriteLine("Add New Customer");

            Console.Write("Full Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Address: ");
            string address = Console.ReadLine() ?? "";

            Console.Write("Phone Number: ");
            string phoneNumber = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(phoneNumber))
            {
                Console.WriteLine("Customer was not added because all fields are required.");
            }
            else
            {
                customers.Add(new Customer(nextCustomerId++, name, email, address, phoneNumber));
                Console.WriteLine("Customer added successfully.");
            }

            Pause();
        }

        //Allows staff to add a new vehicle record
        private void AddVehicle()
        {
            Console.Clear();
            Console.WriteLine("Add New Vehicle");

            Console.Write("Make: ");
            string make = Console.ReadLine() ?? "";

            Console.Write("Model: ");
            string model = Console.ReadLine() ?? "";

            Console.Write("Type: ");
            string type = Console.ReadLine() ?? "";

            Console.Write("Registration Number: ");
            string registrationNumber = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(make) ||
                string.IsNullOrWhiteSpace(model) ||
                string.IsNullOrWhiteSpace(type) ||
                string.IsNullOrWhiteSpace(registrationNumber))
            {
                Console.WriteLine("Vehicle was not added because all fields are required.");
            }
            else
            {
                vehicles.Add(new Vehicle(nextVehicleId++, make, model, type, registrationNumber));
                Console.WriteLine("Vehicle added successfully.");
            }
            Pause();
        }

        //Allows staff to add a new staff member record
        private void AddStaffMember()
        {
            Console.Clear();
            Console.WriteLine("Add New Staff Member");

            Console.Write("Full Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Position: ");
            string position = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(position))
            {
                Console.WriteLine("Staff member was not added because all fields are required.");
            }
            else
            {
                staffMembers.Add(new Staff(nextStaffId++, name, position));
                Console.WriteLine("Staff member added successfully.");
            }
            Pause();
        }

        //Created a new test drive booking if the selected records are valid
        private void CreateBooking()
        {
            Console.Clear();
            Console.WriteLine("Create New Test Drive Booking");

            ViewCustomers(false);
            Console.Write("Enter Customer ID: ");
            int customerId = ReadInt();

            Customer? selectedCustomer = customers.FirstOrDefault(c => c.CustomerId == customerId);

            if (selectedCustomer == null)
            {
                Console.WriteLine("Customer not found.");
                Pause();
                return;
            }

            if (!selectedCustomer.CanBookTestDrive())
            {
                Console.WriteLine("This customer cannot book further test drives because their missed score has reached 3.");
                Pause();
                return;
            }

            ViewVehicles(false);
            Console.Write("Enter vehicle ID: ");
            int vehicleId = ReadInt();

            Vehicle? selectedVehicle = vehicles.FirstOrDefault(v => v.VehicleId == vehicleId);

            if (selectedVehicle == null)
            {
                Console.WriteLine("Vehicle not found.");
                Pause();
                return;
            }

            ViewStaff(false);
            Console.Write("Enter staff ID: ");
            int staffId = ReadInt();

            Staff? selectedStaff = staffMembers.FirstOrDefault(s => s.StaffID == staffId);

            if (selectedStaff == null)
            {
                Console.WriteLine("Staff member not found.");
                Pause();
                return;
            }

            Console.Write("Enter booking date and time, e.g. 06/05/2026 15:30:");
            string dateInput = Console.ReadLine() ?? "";

            if (!DateTime.TryParse(dateInput, out DateTime bookingDateTime))
            {
                Console.WriteLine("Invalid date format.");
                Pause();
                return;
            }

            bool staffAlreadyBooked = bookings.Any(b => b.Staff.StaffID == selectedStaff.StaffID && b.BookingDateTime == bookingDateTime && b.Status == BookingStatus.Booked);

            if (staffAlreadyBooked)
            {
                Console.WriteLine("This staff member is already booked for another test drive at the selected date and time.");
                Pause();
                return;
            }

            bookings.Add(new TestDriveBooking(nextBookingId++, selectedCustomer, selectedVehicle, selectedStaff, bookingDateTime, BookingStatus.Booked));

            Console.WriteLine("Booking created successfully");
            Pause();
        }

        //Displays all current bookings
        private void ViewBookings()
        {
            Console.Clear();
            Console.WriteLine("All Test Drive Bookings");

            if (bookings.Count == 0)
            {
                Console.WriteLine("No bookings found.");
            }
            else
            {
                foreach (TestDriveBooking booking in bookings)
                {
                    Console.WriteLine("============================================");
                    Console.WriteLine($"Booking ID: {booking.BookingId}");
                    Console.WriteLine($"Customer: {booking.Customer.Name}");
                    Console.WriteLine($"Vehicle: {booking.Vehicle.Make} {booking.Vehicle.Model}");
                    Console.WriteLine($"Staff Member: {booking.Staff.Name}");
                    Console.WriteLine($"Date and Time: {booking.BookingDateTime}");
                    Console.WriteLine($"Status: {booking.Status}");
                }
            }

            Pause();
        }

        //Searches customer records by name
        private void SearchCustomers()
        {
            Console.Clear();
            Console.WriteLine("Search Customers By Name");

            Console.Write("Enter name to search: ");
            string searchTerm = Console.ReadLine() ?? "";

            List<Customer> results = customers.Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No customers found matching that name.");
            }
            else
            {
                foreach (Customer customer in results)
                {
                    DisplayCustomer(customer);
                }
            }
            Pause();
        }

        //Searches vehicle records by model
        private void SearchVehicles()
        {
            Console.Clear();
            Console.WriteLine("Search Vehicles By Model");

            Console.Write("Enter model to search: ");
            string searchTerm = Console.ReadLine() ?? "";

            List<Vehicle> results = vehicles.Where(v => v.Model.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No vehicles found matching that model.");
            }
            else
            {
                foreach (Vehicle vehicle in results)
                {
                    DisplayVehicle(vehicle);
                }
            }
            Pause();
        }

        //Updates the status of an existing booking
        private void UpdateBookingStatus()
        {
            Console.Clear();
            Console.WriteLine("Update Booking Status");

            if (bookings.Count == 0)
            {
                Console.WriteLine("No bookings found.");
                Pause();
                return;
            }

            foreach (TestDriveBooking booking in bookings)
            {
                Console.WriteLine($"Booking ID: {booking.BookingId} - Customer: {booking.Customer.Name} - Vehicle: {booking.Vehicle.Make} {booking.Vehicle.Model} {booking.BookingDateTime} - Current Status: {booking.Status}");
            }

            Console.Write("Enter booking ID to update: ");
            int bookingId = ReadInt();

            TestDriveBooking? selectedBooking = bookings.FirstOrDefault(b => b.BookingID == bookingId);

            if (selectedBooking == null)
            {
                Console.WriteLine("Booking not found.");
                Pause();
                return;
            }

            Console.WriteLine("Select new status:");
            Console.WriteLine("1. Booked");
            Console.WriteLine("2. Completed");
            Console.WriteLine("3. Missed");
            Console.WriteLine("4. Cancelled");
            Console.Write("Option: ");

            string statusChoice = Console.ReadLine() ?? "";
            BookingStatus newStatus;

            switch (statusChoice)
            {
                case "1":
                    newStatus = BookingStatus.Booked;
                    break;
                case "2":
                    newStatus = BookingStatus.Completed;
                    break;
                case "3":
                    newStatus = BookingStatus.Missed;
                    break;
                case "4":
                    newStatus = BookingStatus.Cancelled;
                    break;
                default:
                    Console.WriteLine("Invalid status option.");
                    Pause();
                    return;
            }

            bool wasAlreadyMissed = selectedBooking.Status == BookingStatus.Missed;
            selectedBooking.UpdateStatus(newStatus);

            if (newStatus == BookingStatus.Missed && !wasAlreadyMissed)
            {
                selectedBooking.Customer.AddMissedScore();
                Console.WriteLine("Customer missed booking score increased.");

                if (!selectedBooking.Customer.CanBookTestDrive())
                {
                    Console.WriteLine("Customer has reached a missed score of 3 and cannot book further test drives.");
                }
            }

            Console.WriteLine("Booking status updated successfully.");
            Pause();
        }

        //Displays all customers
        private void ViewCustomers(bool pause = true)
        {

            Console.WriteLine("All Customers");

            foreach (Customer customer in customers)
            {
                DisplayCustomer(customer);
            }

            if (pause)
            {
                Pause();
            }
        }

        //Displays all vehicles
        private void ViewVehicles(bool pause = true)
        {
            Console.WriteLine("All Vehicles");

            foreach (Vehicle vehicle in vehicles)
            {
                DisplayVehicle(vehicle);
            }
            if (pause)
            {
                Pause();
            }
        }

        //Displays all staff members
        private void ViewStaff(bool pause = true)
        {
            Console.WriteLine("All Staff Members");

            foreach (Staff staff in staffMembers)
            {
                Console.WriteLine($"ID: {staff.StaffID} | Name: {staff.Name} | Position: {staff.Position}");
            }
            if (pause)
            {
                Pause();
            }
        }

        //Displays one customer record
        private void DisplayCustomer(Customer customer)
        {
            Console.WriteLine("========================================");
            Console.WriteLine($"ID: {customer.CustomerId}");
            Console.WriteLine($"Name: {customer.Name}");
            Console.WriteLine($"Email: {customer.Email}");
            Console.WriteLine($"Address: {customer.Address}");
            Console.WriteLine($"Phone: {customer.PhoneNumber}");
            Console.WriteLine($"Phone: {customer.PhoneNumber}");
            Console.WriteLine($"Missed Score: {customer.MissedScore}/3");
            Console.WriteLine($"Notes: {customer.Notes}");
        }

        //Displays one vehicle record
        private void DisplayVehicle(Vehicle vehicle)
        {
            Console.WriteLine("========================================");
            Console.WriteLine($"ID: {vehicle.VehicleId}");
            Console.WriteLine($"Make: {vehicle.Make}");
            Console.WriteLine($"Model: {vehicle.Model}");
            Console.WriteLine($"Type: {vehicle.VehicleType}");
            Console.WriteLine($"Registration Number: {vehicle.Registration}");
        }

        //Reads a number from the user and returns -1 if invalid
        private int ReadInt()
        {
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int result))
            {
                return result;
            }
            else
            {
                return -1;
            }
        }


        //Pauses the program so the user can read messages before returning to the menu
        private void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Press any key to continue");
            Console.ReadKey();
        }
    }
}