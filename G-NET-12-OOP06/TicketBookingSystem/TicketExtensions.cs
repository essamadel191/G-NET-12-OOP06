namespace G_NET_12_OOP06.TicketBookingSystem
{
    public static class TicketExtensions
    {
        public static string GenerateReceipt(this Ticket ticket)
        {
            string status = ticket.IsBooked ? "Booked" : "Not Booked";
            return $"========== RECEIPT ==========\n" +
                   $"  Movie    : {ticket.MovieName}\n" +
                   $"  Type     : {ticket.GetType().Name}\n" +
                   $"  Price    : {ticket.Price}\n" +
                   $"  Final    : {ticket.CalculateFinalPrice():F2}\n" +
                   $"  Status   : {status}\n" +
                   $"=============================";
        }

        public static decimal TotalRevenue(this Ticket[] tickets)
        {
            decimal total = 0;
            foreach (Ticket ticket in tickets)
            {
                if (ticket != null)
                    total += ticket.CalculateFinalPrice();
            }
            return total;
        }
    }
}
