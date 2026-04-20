namespace TugasLKM1.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int Booking_Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; } = "";
    }
}