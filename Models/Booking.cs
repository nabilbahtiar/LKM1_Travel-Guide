namespace TugasLKM1.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public int Guide_Id { get; set; }
        public int Destination_Id { get; set; }
        public DateTime Booking_Date { get; set; }
        public decimal Total_Price { get; set; }
        public string Status { get; set; } = "";
    }
}