using System.IO;
using DeskCare.Models;
using Microsoft.EntityFrameworkCore;

namespace DeskCare.Data;

public class AppDbContext : DbContext
{
    public DbSet<Issue> Issues => Set<Issue>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DeskCare");
        Directory.CreateDirectory(folder);
        options.UseSqlite($"Data Source={Path.Combine(folder, "deskcare.db")}");
    }
}
