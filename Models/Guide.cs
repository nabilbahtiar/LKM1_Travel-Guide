namespace TugasLKM1.Models
{
    public class Guide
    {
        public int Id { get; set; }
        public int User_Id { get; set; }
        public int Experience_Years { get; set; }
        public string Language { get; set; } = "";
        public decimal Price_Per_Day { get; set; }
    }
}