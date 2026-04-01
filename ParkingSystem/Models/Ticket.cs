namespace ParkingSystem.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string BienSo { get; set; }
        public string LoaiXe { get; set; }
        public string ViTri { get; set; }
        public string Khu { get; set; }

        public DateTime ThoiGianVao { get; set; }
        public DateTime? ThoiGianRa { get; set; }

        public int Tien { get; set; }
    }
}