using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FtpWatcher
{
    public static class Utils
    {
        public static void ExecuteCommand(string command, ILogger logger)
        {
            int exitCode;
            ProcessStartInfo processInfo;
            Process process;

            processInfo = new ProcessStartInfo("cmd.exe", "/c " + command + " & exit")
            {
                CreateNoWindow = false,
                UseShellExecute = false,
                // *** Redirect the output ***
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };
            process = Process.Start(processInfo);
            process.WaitForExit(60000);
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();

            exitCode = process.ExitCode;
            if (!string.IsNullOrEmpty(output) && output.Contains("Updating"))
                logger.LogInformation(output);

            logger.LogInformation(error);
            process.Close();
        }

        public static string ReplaceExtension(this string fileName, string extension)
        {
            if (string.IsNullOrWhiteSpace(extension))
                return fileName;

            return fileName.Replace(extension, "");
        }
        public static string ReplaceTempPathExtension(this string fileName, string extension)
        {
            if (string.IsNullOrWhiteSpace(extension) || fileName.Split('.').Length == 3)
                return fileName;

            return fileName.Replace(extension, "");
        }
        public static string GetOriginalFileName(this string fileName, string extension, ILogger logger)
        {
            try
            {
                var nameParts = fileName.Split('.');
                if(nameParts.Length == 3)
                {
                    return fileName.Split('.').SkipLast(2).Aggregate((a, b) => a + "." + b);
                }
                return  fileName.Replace(extension,"").Split('.').SkipLast(2).Aggregate((a, b) => a + "." + b) + extension;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"fileName: {fileName}");
                throw;
            }
        }


    }
}
