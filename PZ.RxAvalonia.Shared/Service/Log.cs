using System.Diagnostics;
using System.Text;

namespace PZ.RxAvalonia.Shared.Service;

public class LogService
{
    private static string GetLogFilePath()
    {
        string root = AppDomain.CurrentDomain.BaseDirectory;
        string logDir = Path.Join(root, "Logs");
        if (!Directory.Exists(logDir))
        {
            Directory.CreateDirectory(logDir);
        }
        return Path.Combine(logDir, $"log_{DateTime.Now:yyyyMMdd}.txt");
    }

    public void Log(string message)
    {
        var logText = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.ff}] {message}" + Environment.NewLine;
        Debug.WriteLine(logText);
        try
        {
            var logFile = GetLogFilePath();
            File.AppendAllText(logFile, logText, Encoding.UTF8);
        }
        catch (Exception ex)
        {
            // Log failed
            Debug.WriteLine(ex.Message);
        }
    }

    public void Error(Exception ex)
    {
        Log(ex.Message);
    }
}

