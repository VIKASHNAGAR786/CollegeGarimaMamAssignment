using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== CASE STUDY MENU =====");
            Console.WriteLine("1. ATM Banking Simulator");
            Console.WriteLine("2. Inventory Management System");
            Console.WriteLine("3. Online Course Enrollment System");
            Console.WriteLine("4. Hotel Room Booking System");
            Console.WriteLine("5. Library Management System");
            Console.WriteLine("6. Supermarket Billing System");
            Console.WriteLine("7. Employee Attendance and Salary");
            Console.WriteLine("8. Bus Reservation System");
            Console.WriteLine("9. Mobile Recharge Management");
            Console.WriteLine("10. Parking Management System");
            Console.WriteLine("11. Online Food Ordering System");
            Console.WriteLine("12. Electricity Billing System");
            Console.WriteLine("13. Student Grade Processing");
            Console.WriteLine("14. Car Rental Management");
            Console.WriteLine("15. Loan Management System");
            Console.WriteLine("16. Movie Ticket Booking");
            Console.WriteLine("17. Hospital Patient Billing");
            Console.WriteLine("18. Gym Membership Management");
            Console.WriteLine("19. Courier Delivery Charge System");
            Console.WriteLine("20. School Fee Management System");
            Console.WriteLine("21. Restaurant Billing with Multiple Orders");
            Console.WriteLine("0. Exit");

            Console.Write("\nSelect option: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input. Press any key...");
                Console.ReadKey();
                continue;
            }

            if (choice == 0) return;

            Console.Clear();
            switch (choice)
            {
                case 1: ATMAccount.Run(); break;
                case 2: InventoryItem.Run(); break;
                case 3: Student.Run(); break;
                case 4: HotelBooking.Run(); break;
                case 5: LibraryIssue.Run(); break;
                case 6: BillItem.Run(); break;
                case 7: EmployeeSalary.Run(); break;
                case 8: BusReservation.Run(); break;
                case 9: RechargeTransaction.Run(); break;
                case 10: ParkingRecord.Run(); break;
                case 11: FoodOrder.Run(); break;
                case 12: ElectricityBill.Run(); break;
                case 13: StudentResult.Run(); break;
                case 14: CarRental.Run(); break;
                case 15: LoanApplication.Run(); break;
                case 16: MovieTicketBooking.Run(); break;
                case 17: PatientBill.Run(); break;
                case 18: GymSubscription.Run(); break;
                case 19: CourierDelivery.Run(); break;
                case 20: SchoolFee.Run(); break;
                case 21: RestaurantBill.Run(); break;
                default: Console.WriteLine("Invalid option."); break;
            }

            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();
        }
    }
}
