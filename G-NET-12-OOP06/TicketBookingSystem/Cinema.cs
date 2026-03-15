using G_NET_12_OOP06.TicketBookingSystem.Interfaces;

namespace G_NET_12_OOP06.TicketBookingSystem
{
    internal partial class Cinema
    {
        public string CinemaName { get; }
        private Projector _projector = new Projector();
        private Ticket[] _tickets = new Ticket[20];

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
        }

        public void OpenCinema()
        {
            Console.WriteLine("=== Cinema Opened ===");
            _projector.Start();
        }

        public void CloseCinema()
        {
            _projector.Stop();
            Console.WriteLine("=== Cinema Closed ===");
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            return false;
        }

        public static void ProcessTicket(Ticket t)
        {
            ((IPrinting)t).PrintTicket();
        }
    }
}

