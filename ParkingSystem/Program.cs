using ParkingSystem.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    if (!db.ParkingSpots.Any())
    {
        for (int i = 1; i <= 10; i++)
        {
            db.ParkingSpots.Add(new ParkingSystem.Models.ParkingSpot
            {
                TenViTri = "A" + i,
                Khu = "A",
                IsOccupied = false
            });
        }

        for (int i = 1; i <= 10; i++)
        {
            db.ParkingSpots.Add(new ParkingSystem.Models.ParkingSpot
            {
                TenViTri = "B" + i,
                Khu = "B",
                IsOccupied = false
            });
        }

        db.SaveChanges();
    }

    if (!db.Prices.Any())
    {
        db.Prices.Add(new ParkingSystem.Models.Price
        {
            LoaiXe = "XeDap",
            GiaTheoGio = 2000,
            GiaTheoNgay = 5000
        });
        db.Prices.Add(new ParkingSystem.Models.Price
        {
            LoaiXe = "XeMay",
            GiaTheoGio = 5000,
            GiaTheoNgay = 10000
        });

        db.Prices.Add(new ParkingSystem.Models.Price
        {
            LoaiXe = "Oto",
            GiaTheoGio = 20000,
            GiaTheoNgay = 50000
        });

        db.SaveChanges();
    }
}


// middleware
app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();