using Renci.SshNet;
using static System.Net.WebRequestMethods;
using System.IO;
using ServiceBus.ApiGateway.Dashboard.Feature.Deployment;
using System;
using System.Collections.Generic;
using Renci.SshNet.Sftp;
using System.IO.Compression;
using Renci.SshNet.Common;
using Serilog;
using System.Text.RegularExpressions;
using System.Collections;
using System.Linq;
using Swashbuckle.AspNetCore.SwaggerGen;
using Microsoft.Extensions.Hosting;
using System.Threading;
using System.Threading.Tasks;
using System.Text;
using System.Diagnostics;
using System.Net.Sockets;
using System.Net;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Exceptions;
using ConnectionInfo = Renci.SshNet.ConnectionInfo;
namespace ServiceBus.Dashboard.Api.Feature.NodeControlManager.Service;

public class CommandLineHandler
{
    private readonly ConnectionInfo connectionInfo;
    private readonly bool isLocalCommand;

    public CommandLineHandler(string address, string username, string password)
    {
        isLocalCommand = IsLocalCommand(address);
        try
        {
            if (!isLocalCommand)
                connectionInfo = new ConnectionInfo(address, username, new PasswordAuthenticationMethod(username, password));
        }
        catch (Exception ex)
        {
            throw new EntityException($"خطا در اتصال به ssh. آدرس: {address} نام کاربری: {username}", $"خطا در اتصال به ssh. آدرس: {address} نام کاربری: {username}",typeof(CommandLineHandler));
        }
    }

    public CommandLineResult RunCommand(string commandText)
    {
        if (isLocalCommand)
            return RunLocalCommand(commandText);
        return RunSshCommand(commandText);
    }

    public async Task<CommandLineResult> RunCommandShell(string commandText, bool waitForSpecialChar = true)
    {
        if (isLocalCommand)
            return RunLocalCommand(commandText);
        return await RunSshCommandShell(commandText, waitForSpecialChar);
    }

    public void SendFileToPathStream(Stream file, string destinationPath, string filename)
    {
        if (isLocalCommand)
        {
            using (var fileStream = System.IO.File.Create($"{destinationPath}/{filename}"))
            {
                file.Seek(0, SeekOrigin.Begin);
                file.CopyTo(fileStream);
            }
        }
        else
            SshUploadStream(file, destinationPath, filename);
    }

    public void Copy(string sourcePath, string destPath, string newDirectory = null)
    {
        if (isLocalCommand)
        {
            RunLocalCommand($"xcopy {sourcePath} {destPath}{(newDirectory == null ? "" : $"\\{newDirectory}")} /E /H /C /I");
        }
        else
            SshCopy(sourcePath, destPath, newDirectory);
    }


    private bool IsLocalCommand(string address)
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        StaticLogger.Logger.Information($"node ip {address} commander ip {host.AddressList?.Select(m => m.ToString())}");

        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork && ip.ToString() == address)
            {
                StaticLogger.Logger.Information($"node ip and commander ip are equals");
                return true;
            }
        }
        StaticLogger.Logger.Information($"node ip and commander ip are not equals");
        return false;
    }

    #region Local
    private CommandLineResult RunLocalCommand(string command)
    {
        try
        {
            Process process = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo();
            //process.ErrorDataReceived += PProcess_ErrorDataReceived;
            //process.OutputDataReceived += PProcess_OutputDataReceived;
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;
            startInfo.FileName = "cmd.exe";
            startInfo.Arguments = @$"/C {command}";
            process.StartInfo = startInfo;
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            List<string> lines = new List<string>(
                               output.ToString().Split(new string[] { "\r\n" },
                               StringSplitOptions.RemoveEmptyEntries));

            StaticLogger.Logger.Information($"RunLocalCommand: {command} \r\n {lines.ToString()}");

            return new CommandLineResult(true, null, output);
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"Error in RunLocalCommand: {command}");
            return new CommandLineResult(false, ex.Message, null);
        }
    }

    private CommandLineResult RunLocalCommandShell(string command)
    {
        try
        {
            Process process = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo();
            //process.ErrorDataReceived += PProcess_ErrorDataReceived;
            //process.OutputDataReceived += PProcess_OutputDataReceived;
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;
            startInfo.FileName = "powershell.exe";
            startInfo.Arguments = @$"/C {command}";
            process.StartInfo = startInfo;
            process.Start();
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();

            StaticLogger.Logger.Information($"RunLocalCommandShell: {command} \r\n {output}");

            return new CommandLineResult(true, null, output);
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"Error in RunLocalCommandShell: {command}");
            return new CommandLineResult(false, ex.Message, null);
        }
    }
    #endregion



    #region Ssh
    private CommandLineResult RunSshCommand(string commandText)
    {
        try
        {
            //string expectedFingerPrint = "han3baX/AUpteOsiHDTvaFW4l36oXzXIMqh6ZYZRW1k";
            using (var client = new SshClient(connectionInfo))
            {
                client.HostKeyReceived += (sender, e) =>
                {
                    e.CanTrust = true;//expectedFingerPrint.Equals(e.FingerPrintSHA256);
                };
                client.Connect();

                var command = client.CreateCommand(commandText);
                command.Execute();

                StaticLogger.Logger.Information($"RunSshCommand: {commandText} \r\n {command.Result}");

                return new CommandLineResult(string.IsNullOrWhiteSpace(command.Error), command.Error, command.Result);
            }
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"Error in RunSshCommand: {commandText}");
            return new CommandLineResult(false, ex.Message, null);
        }
    }

    private async Task<CommandLineResult> RunSshCommandShell(string commandText, bool waitForSpecialChar = true)
    {
        try
        {
            StreamWriter _writer;
            StreamReader _reader;
            ShellStream _shellStream;

            using (var client = new SshClient(connectionInfo))
            {
                client.HostKeyReceived += (sender, e) =>
                {
                    e.CanTrust = true;//expectedFingerPrint.Equals(e.FingerPrintSHA256);
                };
                client.Connect();
                //if (!client.IsConnected) throw new Exception("SshClient not connected.");

                var terminalModes = new Dictionary<TerminalModes, uint>();
                terminalModes[TerminalModes.TTY_OP_ISPEED] = 0x00009600;
                terminalModes[TerminalModes.TTY_OP_OSPEED] = 0x00009600;
                _shellStream = client.CreateShellStream("xterm", 80, 24, 800, 600, 1024, terminalModes);


                _writer = new StreamWriter(_shellStream) { AutoFlush = true };
                _reader = new StreamReader(_shellStream);

                string commandTxt = $"{commandText} &echo DONE_EXEC";
                _writer.WriteLine(commandTxt);
                _writer.Flush();

                bool isSuccess = false;

                if (!waitForSpecialChar) return new CommandLineResult(true, null, await _reader.ReadToEndAsync());
                StringBuilder cwresults = new StringBuilder();
                bool isFindEcho = false;
                while (!isFindEcho)
                {
                    await Task.Delay(300);
                    string reader = await _reader.ReadToEndAsync();
                    //if (reader.Contains("NOOOOOOOOO\r\r")) { isFindEcho = true; isSuccess = false; break; }
                    string newReader = reader.Replace(commandTxt, "").Replace("C:\\Program Files\\OpenSSH\\home\\ssh>", "");
                    cwresults.Append(newReader);
                    if (newReader.Contains("DONE_EXEC")) { isFindEcho = true; isSuccess = true; break; }
                }

                _writer.Dispose();
                _reader.Dispose();

                List<string> lines = new List<string>(
                               cwresults.ToString().Split(new string[] { "\r\n" },
                               StringSplitOptions.RemoveEmptyEntries));

                lines.RemoveAll(m =>
                    m.StartsWith("Last login:") ||
                    m.StartsWith("Microsoft Windows [") ||
                    m.StartsWith("(c) ") ||
                    m.StartsWith("DONE_EXEC") ||
                    m.StartsWith("\r")
                );

                StaticLogger.Logger.Information($"RunSshCommandShell: {commandText} \r\n {string.Join("\r\n", lines)}");

                return new CommandLineResult(isSuccess, isSuccess ? null : string.Join("\r\n", lines), isSuccess ? string.Join("\r\n", lines) : null);
            }
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"Error in RunSshCommandShell: {commandText}");
            return new CommandLineResult(false, ex.Message, null);
        }
    }

    private void SshUploadStream(Stream file, string destinationPath, string filename)
    {
        try
        {
            using (SftpClient client = new SftpClient(connectionInfo))
            {
                client.Connect();

                var splitedPathDest = destinationPath.Split(":");
                string driveDest = splitedPathDest[0].ToLower();
                string linuxPathDest = $"/cygdrive/{driveDest}/{splitedPathDest[1].Replace("\\", "/").TrimStart('/').TrimEnd('/')}/";

                client.ChangeDirectory(linuxPathDest);

                client.UploadFile(file, $"{linuxPathDest}/{filename}", true);
            }
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"Error in SshUploadStream");
        }
    }

    private void SshCopy(string sourcePath, string destPath, string newDirectory = null)
    {
        try
        {
            using (var sftpClient = new SftpClient(connectionInfo))
            {
                sftpClient.HostKeyReceived += (sender, e) =>
                {
                    e.CanTrust = true;//expectedFingerPrint.Equals(e.FingerPrintSHA256);
                };
                sftpClient.Connect();
                prc(sourcePath, destPath, newDirectory);


                void prc(string sourcePath, string destPath, string newDirectory = null)
                {
                    string linuxPathSource = sourcePath, linuxPathDest = destPath;

                    if (sourcePath.Contains(':') && destPath.Contains(':'))
                    {
                        var splitedPathSource = sourcePath.Split(":");
                        string driveSource = splitedPathSource[0].ToLower();
                        linuxPathSource = $"/cygdrive/{driveSource}/{splitedPathSource[1].Replace("\\", "/").TrimStart('/').TrimEnd('/')}/";

                        var splitedPathDest = destPath.Split(":");
                        string driveDest = splitedPathDest[0].ToLower();
                        linuxPathDest = $"/cygdrive/{driveDest}/{splitedPathDest[1].Replace("\\", "/").TrimStart('/').TrimEnd('/')}/";
                    }


                    sftpClient.ChangeDirectory(linuxPathDest);
                    if (!string.IsNullOrEmpty(newDirectory))
                    {
                        if (!sftpClient.Exists(newDirectory))
                            sftpClient.CreateDirectory(newDirectory);
                        linuxPathDest = $"{linuxPathDest}\\{newDirectory}";
                        sftpClient.ChangeDirectory(linuxPathDest);
                    }

                    var files = sftpClient.ListDirectory(linuxPathSource);
                    foreach (SftpFile file in files)
                    {
                        //sftpClient.UploadFile(, destPath);
                        if ((file.Name != ".") && (file.Name != ".."))
                        {
                            if (file.IsDirectory)
                            {
                                prc($"{linuxPathSource}\\{file.Name}", $"{linuxPathDest}", file.Name);
                            }
                            else
                            {
                                var aaa = sftpClient.WorkingDirectory;

                                var fsIn = sftpClient.OpenRead(file.FullName);
                                //sftpClient.Create(file.FullName);
                                var fsOut = sftpClient.OpenWrite($"{aaa}/{file.Name}");

                                int data;
                                while ((data = fsIn.ReadByte()) != -1)
                                    fsOut.WriteByte((byte)data);

                                fsOut.Flush();
                                fsIn.Close();
                                fsOut.Close();
                            }
                        }
                    }
                }

            }
        }
        catch (Exception ex)
        {
            StaticLogger.Logger.Error(ex, $"Error in SshCopy");
        }
    }
    #endregion

}






public class Log
{
    public static void Verbose(string message) =>
        Console.WriteLine(message);
    public static void Error(string message) =>
        Console.WriteLine(message);
}
public static class StringExt
{
    public static string StringBeforeLastRegEx(this string str, Regex regex)
    {
        var matches = regex.Matches(str);
        return matches.Count > 0
            ? str.Substring(0, matches.Last().Index)
            : str;
    }
    public static bool EndsWithRegEx(this string str, Regex regex)
    {
        var matches = regex.Matches(str);
        return
            matches.Count > 0 &&
            str.Length == (matches.Last().Index + matches.Last().Length);
    }
    public static string StringAfter(this string str, string substring)
    {
        var index = str.IndexOf(substring, StringComparison.Ordinal);
        return index >= 0
            ? str.Substring(index + substring.Length)
            : "";
    }
    public static string[] GetLines(this string str) =>
        Regex.Split(str, "\r\n|\r|\n");
}
public static class UtilExt
{
    public static void ForEach(this IEnumerable sequence, Action<object> func)
    {
        foreach (var item in sequence)
        {
            func(item);
        }
    }
}



public class Ssh
{
    SshClient sshClient;
    ShellStream shell;
    string pwd = "";
    string lastCommand = "";
    static Regex prompt = new Regex("[a-zA-Z0-9_.-]*\\@[a-zA-Z0-9_.-]*\\:\\~[#$] ", RegexOptions.Compiled);
    static Regex pwdPrompt = new Regex("password for .*\\:", RegexOptions.Compiled);
    static Regex promptOrPwd = new Regex(Ssh.prompt + "|" + Ssh.pwdPrompt);
    public void Connect(string url, int port, string user, string pwd)
    {
        Log.Verbose($"Connect Ssh: {user}@{pwd}:{port}");
        var connectionInfo =
            new ConnectionInfo(
                url,
                port,
                user,
                new PasswordAuthenticationMethod(user, pwd));
        this.pwd = pwd;
        this.sshClient = new SshClient(connectionInfo);
        this.sshClient.Connect();
        var terminalMode = new Dictionary<TerminalModes, uint>();
        terminalMode.Add(TerminalModes.ECHO, 53);
        this.shell = this.sshClient.CreateShellStream("", 0, 0, 0, 0, 4096, terminalMode);
        try
        {
            this.Expect(Ssh.prompt);
        }
        catch (Exception ex)
        {
            Log.Error("Exception - " + ex.Message);
            throw;
        }
    }
    public void Disconnect()
    {
        Log.Verbose($"Ssh Disconnect");
        this.sshClient?.Disconnect();
        this.sshClient = null;
    }
    void Write(string commandLine)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Log.Verbose("> " + commandLine);
        Console.ResetColor();
        this.lastCommand = commandLine;
        this.shell.WriteLine(commandLine);
    }
    string Expect(Regex expect, double timeoutSeconds = 60.0)
    {
        var result = this.shell.Expect(expect, TimeSpan.FromSeconds(timeoutSeconds));
        if (result == null)
        {
            throw new Exception($"Timeout {timeoutSeconds}s executing {this.lastCommand}");
        }
        result = result.Contains(this.lastCommand) ? result.StringAfter(this.lastCommand) : result;
        result = result.StringBeforeLastRegEx(Ssh.prompt);
        result = result.Trim();
        result.GetLines().ForEach(x => Log.Verbose(x.ToString()));
        return result;
    }
    public string Execute(string commandLine, double timeoutSeconds = 30.0)
    {
        Exception exception = null;
        var result = "";
        var errorMessage = "failed";
        var errorCode = "exception";
        try
        {
            this.Write(commandLine);
            result = this.Expect(Ssh.promptOrPwd);
            if (result.EndsWithRegEx(pwdPrompt))
            {
                this.Write(this.pwd);
                this.Expect(Ssh.prompt);
            }
            this.Write("echo $?");
            errorCode = this.Expect(Ssh.prompt);
            if (errorCode == "0")
            {
                return result;
            }
            else if (result.Length > 0)
            {
                errorMessage = result;
            }
        }
        catch (Exception ex)
        {
            exception = ex;
            errorMessage = ex.Message;
        }
        throw new Exception($"Ssh error: {errorMessage}, code: {errorCode}, command: {commandLine}", exception);
    }
}