public static class ViewReservationPresentation
{
    private static readonly ReservationLogic _logic =
        new ReservationLogic();

    private static readonly TicketLogic _ticketLogic =
        new TicketLogic();

    public static void ShowMyReservations(AccountModel account)
    {
        if (account == null)
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  > You must log in first.");
            Pause();
            return;
        }

        try
        {
            List<ReservationDetailsModel> reservations =
                _logic.GetReservationDetailsForAccount(account.Id);

            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine("                 MY RESERVATIONS                  ");
            Console.WriteLine("==================================================");
            Console.WriteLine();

            DisplayReservations(reservations);
        }
        catch (Exception)
        {
            Console.WriteLine("  > Unable to load reservations.");
        }

        Pause();
    }

    public static void ShowAllReservations(AccountModel account)
    {
        if (account == null ||
            (!string.Equals(account.Role.ToString(), "Admin",
                StringComparison.OrdinalIgnoreCase) &&
             !string.Equals(account.Role.ToString(), "Administrator",
                StringComparison.OrdinalIgnoreCase)))
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("  > Access denied. Admin only.");
            Pause();
            return;
        }

        try
        {
            List<ReservationDetailsModel> reservations =
                _logic.GetAllReservationDetails();

            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("==================================================");
            Console.WriteLine("            ALL CUSTOMER RESERVATIONS             ");
            Console.WriteLine("==================================================");
            Console.WriteLine();

            DisplayReservations(reservations);
        }
        catch (Exception)
        {
            Console.WriteLine("  > Unable to load reservations.");
        }

        Pause();
    }

    private static void DisplayReservations(
        List<ReservationDetailsModel> reservations)
    {
        if (reservations.Count == 0)
        {
            Console.WriteLine("  > No reservations found.");
            return;
        }

        foreach (ReservationDetailsModel reservation in reservations)
        {
            Console.WriteLine("==================================================");
            Console.WriteLine($"  Reservation ID : {reservation.ReservationId}");
            Console.WriteLine($"  Customer       : {reservation.CustomerName}");
            Console.WriteLine($"  Route          : {reservation.DepartureCity} -> {reservation.DestinationCity}");
            Console.WriteLine($"  Departure      : {reservation.DepartureDateTime}");
            Console.WriteLine();

            DisplayReservationFoodOrders(reservation);

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"  TOTAL PRICE    : EUR {reservation.TotalPrice:F2}");
            Console.WriteLine($"  Status         : {reservation.Status}");

            if (reservation.BookingGroupId.HasValue)
            {
                Console.WriteLine(
                    $"  Booking Group  : {reservation.BookingGroupId.Value}");
            }

            Console.WriteLine("==================================================");
            Console.WriteLine();
        }
    }

    // Displays passengers, tickets and saved food orders.
    private static void DisplayReservationFoodOrders(
        ReservationDetailsModel reservation)
    {
        List<TicketDisplayModel> tickets =
            _ticketLogic.GetTicketsByReservationId(
                reservation.ReservationId);

        if (tickets.Count == 0)
        {
            Console.WriteLine("  Passengers:");

            if (reservation.Passengers.Count == 0)
            {
                Console.WriteLine("    No passenger details found.");
            }
            else
            {
                foreach (ReservationPassengerDetailsModel passenger
                    in reservation.Passengers)
                {
                    Console.WriteLine(
                        $"    - {passenger.FirstName} {passenger.LastName} | Seat: {passenger.SeatNumber}");
                }
            }

            Console.WriteLine();
            return;
        }

        for (int i = 0; i < tickets.Count; i++)
        {
            TicketDisplayModel ticket = tickets[i];

            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine($"  PASSENGER {i + 1}");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine(
                $"  Name   : {ticket.FirstName} {ticket.LastName}");

            Console.WriteLine(
                $"  Ticket : #{ticket.Id}");

            Console.WriteLine(
                $"  Seat   : {ticket.SeatNumber}");

            FoodOrderHistoryPresentation.ShowFoodOrders(
                ticket.Id);
        }
    }

    private static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("  Press any key to return to the menu...");
        Console.ReadKey();
    }
}