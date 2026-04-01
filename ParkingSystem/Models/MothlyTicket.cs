using System;

namespace ParkingSystem.Models
{
    public class MonthlyTicket
    {
        public int Id { get; set; }
        public string BienSo { get; set; }
        public string LoaiXe { get; set; }

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayHetHan { get; set; }
    }
}