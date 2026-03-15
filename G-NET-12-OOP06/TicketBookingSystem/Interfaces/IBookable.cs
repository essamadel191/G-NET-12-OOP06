namespace G_NET_12_OOP06.TicketBookingSystem.Interfaces
{
    public interface IBookable
    {
        bool IsBooked { get; }
        void Book();
        void Cancel();
    }
}
