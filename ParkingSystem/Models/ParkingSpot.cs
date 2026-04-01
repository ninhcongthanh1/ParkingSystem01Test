namespace ParkingSystem.Models
{
    public class ParkingSpot
    {
        public int Id { get; set; }
        public string TenViTri { get; set; } // A1
        public string Khu { get; set; } // A, B, C
        public bool IsOccupied { get; set; }
    }
}