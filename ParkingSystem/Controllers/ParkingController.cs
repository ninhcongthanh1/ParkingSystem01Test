using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using ParkingSystem.Data;
using ParkingSystem.Models;
using System.IO;
using System.Linq;

namespace ParkingSystem.Controllers
{
    public class ParkingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ParkingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var spots = _context.ParkingSpots.ToList();
            return View(spots);
        }

        //[HttpPost]
        //public IActionResult CheckIn(string bienSo, string loaiXe, string viTri)
        //{
        //    var spot = _context.ParkingSpots.FirstOrDefault(s => s.TenViTri == viTri && !s.IsOccupied);

        //    if (spot == null)
        //        return Content("Vị trí không hợp lệ hoặc đã có xe");

        //    spot.IsOccupied = true;

        //    var ticket = new Ticket
        //    {
        //        BienSo = bienSo,
        //        LoaiXe = loaiXe,
        //        ViTri = spot.TenViTri,
        //        Khu = spot.Khu,
        //        ThoiGianVao = DateTime.Now
        //    };

        //    _context.Tickets.Add(ticket);
        //    _context.SaveChanges();

        //    return RedirectToAction("Index");
        //}

        [HttpPost]
        public IActionResult CheckIn(string bienSo, string loaiXe, string viTri)
        {
            var spot = _context.ParkingSpots.FirstOrDefault(s => s.TenViTri == viTri && !s.IsOccupied);

            if (spot == null)
                return Content("Vị trí không hợp lệ");

            spot.IsOccupied = true;

            //kiem tra ve thang
            var monthly = _context.MonthlyTickets
                .FirstOrDefault(x => x.BienSo == bienSo && x.NgayHetHan >= DateTime.Now);

            var ticket = new Ticket
            {
                BienSo = bienSo,
                LoaiXe = loaiXe,
                ViTri = spot.TenViTri,
                Khu = spot.Khu,
                ThoiGianVao = DateTime.Now,
                Tien = 0 // mặc định
            };

            //khong phai ve thang:
            if (monthly != null)
            {
                ticket.Tien = 0;
            }

            _context.Tickets.Add(ticket);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult List(string search)
        {
            var tickets = _context.Tickets.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                tickets = tickets.Where(t => t.BienSo.Contains(search));
            }

            return View(tickets.ToList());
        }

        //public IActionResult CheckOut(int id)
        //{
        //    var ticket = _context.Tickets.Find(id);
        //    if (ticket == null) return NotFound();

        //    ticket.ThoiGianRa = DateTime.Now;

        //    var price = _context.Prices.FirstOrDefault(p => p.LoaiXe == ticket.LoaiXe);

        //    var hours = (ticket.ThoiGianRa.Value - ticket.ThoiGianVao).TotalHours;

        //    if (price != null)
        //        ticket.Tien = (int)Math.Ceiling(hours) * price.GiaTheoGio;

        //    var spot = _context.ParkingSpots.FirstOrDefault(s => s.TenViTri == ticket.ViTri);
        //    if (spot != null)
        //        spot.IsOccupied = false;

        //    _context.SaveChanges();

        //    return RedirectToAction("List");
        //}

        public IActionResult CheckOut(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();

            ticket.ThoiGianRa = DateTime.Now;

            var monthly = _context.MonthlyTickets
                .FirstOrDefault(x => x.BienSo == ticket.BienSo && x.NgayHetHan >= DateTime.Now);

            if (monthly != null)
            {
                ticket.Tien = 0;
            }
            else
            {
                var price = _context.Prices.FirstOrDefault(p => p.LoaiXe == ticket.LoaiXe);
                var hours = (ticket.ThoiGianRa.Value - ticket.ThoiGianVao).TotalHours;

                if (price != null)
                    ticket.Tien = (int)Math.Ceiling(hours) * price.GiaTheoGio;
            }

            var spot = _context.ParkingSpots
                .FirstOrDefault(s => s.TenViTri == ticket.ViTri);

            if (spot != null)
                spot.IsOccupied = false;

            _context.SaveChanges();

            return RedirectToAction("List");
        }

        public IActionResult ExportExcel()
        {
            var tickets = _context.Tickets.ToList();

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("BaoCao");

                // Header
                ws.Cell(1, 1).Value = "Biển số";
                ws.Cell(1, 2).Value = "Loại xe";
                ws.Cell(1, 3).Value = "Khu";
                ws.Cell(1, 4).Value = "Vị trí";
                ws.Cell(1, 5).Value = "Vào";
                ws.Cell(1, 6).Value = "Ra";
                ws.Cell(1, 7).Value = "Tiền";

                int row = 2;

                foreach (var t in tickets)
                {
                    ws.Cell(row, 1).Value = t.BienSo;
                    ws.Cell(row, 2).Value = t.LoaiXe;
                    ws.Cell(row, 3).Value = t.Khu;
                    ws.Cell(row, 4).Value = t.ViTri;
                    ws.Cell(row, 5).Value = t.ThoiGianVao;
                    ws.Cell(row, 6).Value = t.ThoiGianRa;
                    ws.Cell(row, 7).Value = t.Tien;
                    row++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "BaoCao.xlsx");
                }
            }
        }
        //public IActionResult Report()
        //{
        //    var data = _context.Tickets
        //        .Where(t => t.ThoiGianRa != null)
        //        .GroupBy(t => new { t.ThoiGianRa.Value.Year, t.ThoiGianRa.Value.Month })
        //        .Select(g => new
        //        {
        //            Thang = g.Key.Month,
        //            Nam = g.Key.Year,
        //            TongTien = g.Sum(x => x.Tien)
        //        })
        //        .ToList();

        //    return View(data);
        //}
        public IActionResult Report()
        {
            var data = _context.Tickets
                .Where(t => t.ThoiGianRa != null)
                .GroupBy(t => new { t.ThoiGianRa.Value.Year, t.ThoiGianRa.Value.Month })
                .Select(g => new
                {
                    Thang = g.Key.Month,
                    Nam = g.Key.Year,
                    TongTien = g.Sum(x => x.Tien)
                })
                .OrderBy(x => x.Nam).ThenBy(x => x.Thang)
                .ToList();

            ViewBag.Labels = data.Select(x => "T" + x.Thang + "/" + x.Nam).ToList();
            ViewBag.Data = data.Select(x => x.TongTien).ToList();

            return View(data);
        }

        public IActionResult CreateMonthly()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateMonthly(string bienSo, string loaiXe, int soThang)
        {
            var ticket = new MonthlyTicket
            {
                BienSo = bienSo,
                LoaiXe = loaiXe,
                NgayBatDau = DateTime.Now,
                NgayHetHan = DateTime.Now.AddMonths(soThang)
            };

            _context.MonthlyTickets.Add(ticket);
            _context.SaveChanges();

            return RedirectToAction("ListMonthly");
        }

        public IActionResult ListMonthly()
        {
            var list = _context.MonthlyTickets.ToList();
            return View(list);
        }
    }
}