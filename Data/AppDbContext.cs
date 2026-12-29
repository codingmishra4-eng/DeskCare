using System.IO;
using DeskCare.Models;
using Microsoft.EntityFrameworkCore;

namespace DeskCare.Data;

public class AppDbContext : DbContext
{
    private readonly string _path;

    public AppDbContext(string path) => _path = path;

    public DbSet<Issue> Issues => Set<Issue>();

    public static string DefaultPath()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DeskCare");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, "deskcare.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options) =>
        options.UseSqlite($"Data Source={_path}");
}
