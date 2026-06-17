namespace hotelmanagementsystem.Models
{
    public class Room
    {
        public int RoomId { get; set; }

        public required string RoomNumber { get; set; }

        public required string RoomType { get; set; }

        public decimal PricePerDay { get; set; }

        public required string Status { get; set; }
    }
}