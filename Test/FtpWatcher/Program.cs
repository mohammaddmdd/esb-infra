using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using FtpWatcher;
using Serilog;

Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);

ConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
IConfiguration config = configurationBuilder
    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, true).Build();

var serilogSettings = new ConfigurationBuilder()
    .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("serilogsettings.json", optional: true)
            .Build();

var configs = new LoggerConfiguration()
    .Destructure.AsScalar<byte[]>()
    .ReadFrom.Configuration(serilogSettings)
    .CreateLogger();

Log.Logger = configs;
IHost host = Host.CreateDefaultBuilder(args)

    .UseSerilog(configs)
    .UseWindowsService(options =>
    {
        options.ServiceName = "FtpWatcher";
    })
    .ConfigureServices(services =>
    {
        services.AddHostedService<Worker>();
        services.Configure<Options>(config);
        services.AddScoped<IFtpWatcherService, FtpWatcherService>();
        services.AddScoped<IGitWatcherService, GitWatcherService>();
    })
    .Build();

await host.RunAsync();



//ConfigurationBuilder configurationBuilder = new ConfigurationBuilder();
//IConfiguration config = configurationBuilder
//    .SetBasePath(Directory.GetCurrentDirectory())
//    .AddJsonFile("appsettings.json", optional: false).Build();
//var srcAddress = config["SrcAddress"];
//var ftpAddress = config["FtpAddress"];
//var ftpUserName = config["FtpUserName"];
//var ftpPassword = config["FtpPassword"];
//var uploadDirectory = config["UploadDirectory"];
//var downloadDirectoryFormat = config["DownloadDirectory"];
//var mode = config["Mode"];
//ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;


//Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");
//Console.WriteLine("++++++++++++++++++++++++++++++++++++++++++++++++++++++AppStart+++++++++++++++++++++++++++++++++++++++++++++++++++++");
//Console.WriteLine("+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++");

//var tempAddress = srcAddress + "\\Temp";
//var tempPathsAddress = srcAddress + "\\TempPaths";
//var zipAddress = srcAddress + "\\uploadingfile.zip";//
//string downloadDirectory;

//if (mode == "FtpReader")
//    Watch();
//else
//    FetchFilesFromRepo();

//static void ExecuteCommand(string command)
//{
//    int exitCode;
//    ProcessStartInfo processInfo;
//    Process process;

//    processInfo = new ProcessStartInfo("cmd.exe", "/c " + command)
//    {
//        CreateNoWindow = true,
//        UseShellExecute = false,
//        // *** Redirect the output ***
//        RedirectStandardError = true,
//        RedirectStandardOutput = true
//    };
//    process = Process.Start(processInfo);
//    process.WaitForExit();
//    string output = process.StandardOutput.ReadToEnd();
//    string error = process.StandardError.ReadToEnd();

//    exitCode = process.ExitCode;
//    if (!string.IsNullOrEmpty(output) && output.Contains("Updating"))
//        Console.WriteLine(output);
//    process.Close();
//}

//void Watch()
//{

//    while (true)
//    {
//        if (!Directory.Exists(srcAddress))
//            Directory.CreateDirectory(srcAddress);

//        try
//        {
//            var date = DateTime.Now;
//            downloadDirectory = string.Format(downloadDirectoryFormat, date.ToString("yyyyMMdd"));

//            var files = ListFiles(downloadDirectory);
//            if (files.Any())
//            {
//                var lines = new List<string>();
//                if (File.Exists(srcAddress + "\\History.txt"))
//                    lines = File.ReadAllLines(srcAddress + "\\History.txt")
//                        .Where(a => a.StartsWith(date.ToString("yyyyMMdd")))
//                        .Select(a => a.Replace(date.ToString("yyyyMMdd"), ""))
//                        .ToList();

//                var newFiles = files.Where(a => !lines.Any(b => b == a));
//                var downloadFileAddress = srcAddress + "\\Temp";
//                if (!newFiles.Any())
//                    continue;

//                foreach (var item in newFiles)
//                {
//                    if (Directory.Exists(downloadFileAddress))
//                        Directory.Delete(downloadFileAddress);

//                    Directory.CreateDirectory(downloadFileAddress);

//                    DownloadFileFTP(downloadFileAddress + "\\temp.zip", item);
//                    UnZipFiles(downloadFileAddress + "\\temp.zip");

//                    if (Directory.Exists(downloadFileAddress))
//                        Directory.Delete(downloadFileAddress, true);
//                }

//                File.Delete(srcAddress + "\\History.txt");
//                File.WriteAllLines(srcAddress + "\\History.txt", (lines.Union(files)).Select(a => date.ToString("yyyyMMdd") + a));
//            }

//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex.Message);
//            Console.WriteLine(ex.StackTrace);
//        }
//        finally
//        {
//            Thread.Sleep(1000);
//        }
//    }
//}

//List<string> ListFiles(string fileDirectory)
//{
//    var res = new List<string>();

//    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(string.Format("ftp://{0}//{1}", ftpAddress, fileDirectory));
//    request.Method = WebRequestMethods.Ftp.ListDirectory;
//    request.EnableSsl = true;
//    request.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
//    FtpWebResponse response = (FtpWebResponse)request.GetResponse();
//    Stream responseStream = response.GetResponseStream();
//    StreamReader reader = new StreamReader(responseStream);
//    string names = reader.ReadToEnd();

//    reader.Close();
//    response.Close();

//    res = names.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries).ToList();

//    return res;
//}

//void DownloadFileFTP(string outputPath, string fileName)
//{
//    string ftpfullpath = "ftp://" + ftpAddress + "//" + downloadDirectory + "//" + fileName;
//    int bytesRead = 0;
//    byte[] buffer = new byte[2048];

//    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpfullpath);
//    request.Method = WebRequestMethods.Ftp.DownloadFile;
//    request.EnableSsl = true;
//    // This example assumes the FTP site uses anonymous logon.
//    request.Credentials = new NetworkCredential(ftpUserName, ftpPassword);

//    FtpWebResponse response = (FtpWebResponse)request.GetResponse();

//    Stream reader = response.GetResponseStream();

//    FileStream fileStream = new FileStream(outputPath, FileMode.Create);

//    while (true)
//    {
//        bytesRead = reader.Read(buffer, 0, buffer.Length);

//        if (bytesRead == 0)
//            break;

//        fileStream.Write(buffer, 0, bytesRead);
//    }
//    fileStream.Close();

//    Console.WriteLine($"Download Complete. Status: {response.StatusDescription}, Url: {ftpfullpath}");
//    reader.Close();
//    response.Close();

//}

//bool IsNewFile(FileInfo fileInfo, string tempFile)
//{
//    var res = false;
//    try
//    {
//        res = (tempFile.Replace("\\TempPaths", "")
//            != (fileInfo.FullName.Replace(fileInfo.Extension, "") + "." + fileInfo.LastWriteTime.Ticks + "." + fileInfo.Length + fileInfo.Extension));
//    }
//    catch (Exception ex)
//    {
//        Console.WriteLine(ex.Message + $"FileInfoName: {fileInfo.FullName}, FileInfoExtension: {fileInfo.Extension}, tempFile: {tempAddress}");
//    }
//    return res;
//}

//void FetchFilesFromRepo()
//{
//    while (true)
//    {
//        try
//        {
//            if (!Directory.Exists(srcAddress))
//            {
//                Console.WriteLine("src Directory is not exits");
//                continue;
//            }

//            ExecuteCommand("cd c:\\esbdep & pull");

//            if (!Directory.Exists(tempAddress))
//                Directory.CreateDirectory(tempAddress);
//            if (!Directory.Exists(tempPathsAddress))
//                Directory.CreateDirectory(tempPathsAddress);

//            var sourceFiles = Directory.EnumerateFiles(srcAddress, "*", SearchOption.AllDirectories);
//            var tempFiles = Directory.EnumerateFiles(tempPathsAddress, "*", SearchOption.AllDirectories);


//            var newFiles = sourceFiles.Select(a =>
//                new FileInfo(a)
//            ).Where(a =>
//            !a.FullName.Contains("\\Push.cmd") &&
//            !a.FullName.Contains("\\Pull.cmd") &&
//            !a.FullName.Contains("\\uploadingfile.zip") &&
//            !a.FullName.Contains("\\.gitignore") &&
//            !a.FullName.Contains("\\TempPaths") &&
//            !a.FullName.Contains("\\Temp") &&
//            !a.FullName.Contains("\\.git\\") &&
//            !a.FullName.Contains("\\.vs\\"))
//            .Where(a => tempFiles.All(b => IsNewFile(a, b)));

//            if (newFiles.Count() == 0)
//                continue;

//            foreach (var item in newFiles)
//            {
//                var directoryName = Path.GetDirectoryName(item.FullName);
//                if (!Directory.Exists(directoryName.Replace(srcAddress, tempPathsAddress)))
//                    Directory.CreateDirectory(directoryName.Replace(srcAddress, tempPathsAddress));

//                if (!Directory.Exists(directoryName.Replace(srcAddress, tempAddress)))
//                    Directory.CreateDirectory(directoryName.Replace(srcAddress, tempAddress));

//                if (!File.Exists(item.FullName.Replace(srcAddress, tempPathsAddress).Replace(item.Extension, "") + "." + item.LastWriteTime.Ticks + "." + item.Length + item.Extension))
//                {
//                    File.Create(item.FullName.Replace(srcAddress, tempPathsAddress).Replace(item.Extension, "") + "." + item.LastWriteTime.Ticks + "." + item.Length + item.Extension);
//                    File.Copy(item.FullName, item.FullName.Replace(srcAddress, tempAddress), true);
//                }
//            }

//            ZipFiles();
//            WriteToFtp(zipAddress);
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine(ex.Message);
//            Console.WriteLine(ex.StackTrace);
//        }
//        finally { Thread.Sleep(1000); }
//    }
//}


//void ZipFiles()
//{
//    if (File.Exists(zipAddress))
//        File.Delete(zipAddress);

//    ZipFile.CreateFromDirectory(tempAddress, zipAddress, CompressionLevel.Fastest, false);
//    Directory.Delete(tempAddress, true);
//}


//void UnZipFiles(string zipAddress)
//{
//    if (!File.Exists(zipAddress))
//        return;

//    ZipFile.ExtractToDirectory(zipAddress, srcAddress, true);
//}


//void WriteToFtp(string srcFileAddress)
//{
//    MakeFTPDir();
//    var fileName = $"{DateTime.Now.TimeOfDay.TotalMilliseconds}.zip";

//    var uploadUrl = string.Format("ftp://{0}/{1}/{2}", ftpAddress, uploadDirectory, fileName);
//    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(uploadUrl);

//    Console.WriteLine(uploadUrl);
//    request.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
//    request.Proxy = null;
//    request.KeepAlive = true;
//    request.UseBinary = true;
//    request.Method = WebRequestMethods.Ftp.UploadFile;
//    request.EnableSsl = true;
//    byte[] fileContents = File.ReadAllBytes(srcFileAddress);
//    request.ContentLength = fileContents.Length;
//    Stream requestStream = request.GetRequestStream();
//    requestStream.Write(fileContents, 0, fileContents.Length);
//    requestStream.Close();
//    FtpWebResponse response = (FtpWebResponse)request.GetResponse();
//    Console.WriteLine("File Uploaded. status: {0}, Url: {1}", response.StatusDescription, uploadUrl);

//}

//void MakeFTPDir()
//{
//    FtpWebRequest reqFTP = null;
//    Stream ftpStream = null;

//    string[] subDirs = uploadDirectory.Split('/');

//    string currentDir = string.Format("ftp://{0}", ftpAddress);

//    foreach (string subDir in subDirs)
//    {
//        try
//        {
//            currentDir = currentDir + "/" + subDir;
//            reqFTP = (FtpWebRequest)FtpWebRequest.Create(currentDir);
//            reqFTP.Method = WebRequestMethods.Ftp.MakeDirectory;
//            reqFTP.UseBinary = true;
//            reqFTP.EnableSsl = true;
//            reqFTP.Credentials = new NetworkCredential(ftpUserName, ftpPassword);
//            FtpWebResponse response = (FtpWebResponse)reqFTP.GetResponse();
//            ftpStream = response.GetResponseStream();
//            ftpStream.Close();
//            response.Close();
//        }
//        catch (Exception ex) { }
//    }
//}
