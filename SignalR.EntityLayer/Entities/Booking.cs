namespace SignalR.EntityLayer.Entites
{
    public class Booking
    {
        public int BookingId { get; set; }
        public string BookingNameSurname { get; set; }
        public string Description { get; set; }
        public string BookingPhone { get; set; }
        public string BookingEmail { get; set; }
        public int BookingPersonCount { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
