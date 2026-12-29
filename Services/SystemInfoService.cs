using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace DeskCare.Services;

public record DriveRow(string Name, string Free, string Total, string Used);
public record ProcessRow(string Name, int Id, double MemoryMb);

public static class SystemInfoService
{
    private const double Gb = 1024 * 1024 * 1024;

    public static string GetOs() =>
        $"{RuntimeInformation.OSDescription} ({RuntimeInformation.OSArchitecture})";

    public static string GetMemory()
    {
        var status = new MemoryStatus { Length = (uint)Marshal.SizeOf<MemoryStatus>() };
        if (!GlobalMemoryStatusEx(ref status)) return "Unavailable";
        return $"{status.AvailablePhysical / Gb:F1} GB free of {status.TotalPhysical / Gb:F1} GB";
    }

    public static List<DriveRow> GetDrives() =>
        DriveInfo.GetDrives()
            .Where(d => d.IsReady)
            .Select(d => new DriveRow(
                d.Name,
                $"{d.AvailableFreeSpace / Gb:F1} GB",
                $"{d.TotalSize / Gb:F1} GB",
                $"{1 - (double)d.AvailableFreeSpace / d.TotalSize:P0}"))
            .ToList();

    public static List<ProcessRow> GetTopProcesses(int count = 15)
    {
        var rows = new List<ProcessRow>();
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try
                {
                    rows.Add(new ProcessRow(process.ProcessName, process.Id,
                        Math.Round(process.WorkingSet64 / (1024.0 * 1024), 1)));
                }
                catch (InvalidOperationException)
                {
                    // The process closed while we were reading it.
                }
            }
        }
        return rows.OrderByDescending(r => r.MemoryMb).Take(count).ToList();
    }

    // .NET has no simple "free RAM" property, so we call the Windows API.
    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatus
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatus status);
}
