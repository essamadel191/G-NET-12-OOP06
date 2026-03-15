using G_NET_12_OOP06.TicketBookingSystem.Interfaces;

namespace G_NET_12_OOP06.TicketBookingSystem
{
    internal partial class Cinema
    {
        public void PrintAllTickets()
        {
            Console.WriteLine("--- All Tickets (from Cinema.Reporting) ---");
            foreach (Ticket ticket in _tickets)
            {
                if (ticket != null)
                    ((IPrinting)ticket).PrintTicket();
            }
        }

        public void ShowStatistics()
        {
            int total = 0;
            int booked = 0;
            decimal revenue = 0;

            foreach (Ticket ticket in _tickets)
            {
                if (ticket == null) continue;
                total++;
                if (ticket.IsBooked)
                {
                    booked++;
                    revenue += ticket.CalculateFinalPrice();
                }
            }

            Console.WriteLine($"--- Cinema Statistics ---");
            Console.WriteLine($"Total Tickets : {total}");
            Console.WriteLine($"Booked        : {booked}");
            Console.WriteLine($"Total Revenue : {revenue:F2}");
        }
    }
}
