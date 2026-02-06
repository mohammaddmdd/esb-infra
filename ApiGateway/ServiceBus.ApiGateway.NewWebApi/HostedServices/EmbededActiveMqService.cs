using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.NewWebApi.MediatorWatcher;
using System.ComponentModel;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace ServiceBus.ApiGateway.NewWebApi.HostedServices;

public class EmbededActiveMqService : IHostedService
{
    private readonly ILogger<EmbededActiveMqService> logger;
    private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment environment;

    Task bgRunner;
    CancellationTokenSource ctRunner;

    Task bgHealthCheck;
    CancellationTokenSource ctHealthCheck;

    private string activemqPid = string.Empty;

    public EmbededActiveMqService(ILogger<EmbededActiveMqService> logger, Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment)
    {
        this.logger = logger;
        environment = _environment;
    }
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation($"############ START {nameof(EmbededActiveMqService)} HOSTED SERVICE ############");


        ctHealthCheck = new CancellationTokenSource();

        if (!File.Exists($"{environment.WebRootPath}/embeded-activemq/extracted.txt"))
            await ExtractActiveMq();

        InitTasks();
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation($"############ STOP {nameof(EmbededActiveMqService)} HOSTED SERVICE ############");

        if (bgRunner!= null && !bgRunner.IsCompleted)
        {
            ctRunner.Cancel();
            bgRunner.Wait();
        }

        if (bgHealthCheck != null && !bgHealthCheck.IsCompleted)
        {
            ctHealthCheck.Cancel();
            bgHealthCheck.Wait();
        }

        await KillActiveMq();
    }

    private void InitTasks()
    {
        ctRunner = new CancellationTokenSource();
        var tokenRunner = ctRunner.Token;
        bgRunner = Task.Run(async () =>
        {
            try
            {
                while (!tokenRunner.IsCancellationRequested)
                    await RunActiveMq();
            }
            catch (OperationCanceledException)
            {
                logger.LogWarning("RunActiveMq was cancelled");
            }
        });

        ctHealthCheck = new CancellationTokenSource();
        var tokenHealthCheck = ctHealthCheck.Token;
        bgHealthCheck = Task.Run(async () =>
        {
            try
            {
                while (!tokenHealthCheck.IsCancellationRequested)
                    await HealthCheckActiveMq();
            }
            catch (OperationCanceledException)
            {
                logger.LogWarning("HealthCheckActiveMq was cancelled");
            }
        });
    }

    private async Task ExtractActiveMq()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            logger.LogInformation("OS is Windows for Extract");
            await RunProcess("cmd.exe", $"/C powershell Expand-Archive -Force {environment.WebRootPath}\\embeded-activemq.zip {environment.WebRootPath}", false, false, false, false);
            File.CreateText($"{environment.WebRootPath}\\embeded-activemq\\extracted.txt");
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            logger.LogInformation("OS is Linux for Extract");
            await RunProcess("/bin/bash", $"-c\"unzip -o {environment.WebRootPath}\\embeded-activemq.zip {environment.WebRootPath}\"", false, true, false, false);
            File.CreateText($"{environment.WebRootPath}\\embeded-activemq\\extracted.txt");
        }
        else
        {
            logger.LogError("NOT VALID OS");
        }
    }

    private async Task RunActiveMq()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            logger.LogInformation("OS is Windows for Running");
            await RunProcess("cmd.exe", $"/C {environment.WebRootPath}/embeded-activemq/bin/activemq start", false, false, true, true);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            logger.LogInformation("OS is Linux for Running");
            var pid = await RunProcess("/bin/bash", $"-c \"{environment.WebRootPath}/embeded-activemq/bin/activemq start\"", false, true, true, true);
            if (!string.IsNullOrWhiteSpace(pid))
                await RunProcess("/bin/bash", $"-c \"tail --pid={pid} -f /dev/null\"", false, true, false, false);
        }
        else
        {
            logger.LogError("NOT VALID OS");
        }

        logger.LogWarning("embeded-activemq exited");
    }

    private async Task KillActiveMq()
    {
        logger.LogInformation($"killing pid: {activemqPid}");
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            await RunProcess("cmd.exe", $"/C kill {activemqPid}", false, false, false, false);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            await RunProcess("/bin/bash", $"-c \"kill {activemqPid}\"", false, true, false, false);
        }
        logger.LogInformation($"killed pid: {activemqPid}");
    }

    public async Task<string> RunProcess(string filename, string args, bool useShellExecute, bool createNoWindow, bool redirectStandardOutput, bool redirectStandardError)
    {
        try
        {
            logger.LogInformation($"RunProcess filename: {filename} | args: {args} | useShellExecute: {useShellExecute} | createNoWindow: {createNoWindow} | redirectStandardOutput: {redirectStandardOutput} | redirectStandardError: {redirectStandardError} | on {DateTime.Now}");
            Process process = new Process();
            ProcessStartInfo startInfo = new ProcessStartInfo();
            startInfo.UseShellExecute = useShellExecute;
            startInfo.CreateNoWindow = createNoWindow;
            startInfo.RedirectStandardOutput = redirectStandardOutput;
            startInfo.RedirectStandardError = redirectStandardError;
            startInfo.FileName = filename;//"D:\\Desktop\\apache-activemq\\bin\\activemq.jar";
            startInfo.Arguments = @$"{args}"; //  /C
            process.StartInfo = startInfo;

            if (redirectStandardOutput)
                process.OutputDataReceived += (sender, data) =>
                {
                    if (data.Data != null && (data.Data.StartsWith("INFO: Process with pid") || data.Data.StartsWith("INFO: pidfile created")))
                    {
                        var regex = new Regex(@"'([0-9]*)'");
                        activemqPid = regex.Matches(data.Data)?.FirstOrDefault()?.Value;
                        activemqPid = activemqPid?.Replace("pid ", "").Replace("'", "");

                        logger.LogInformation($"pid from Regex: {activemqPid}");
                    }
                    logger.LogDebug($"OutputDataReceived: {data.Data}");
                };

            if (redirectStandardError)
                process.ErrorDataReceived += (sender, data) =>
                {
                    logger.LogDebug($"ErrorDataReceived: {data.Data}");
                };

            process.Start();
            logger.LogInformation($"pid from process.Id: {process.Id}");

            if (redirectStandardOutput)
            {
                process.BeginOutputReadLine();
            }

            if (redirectStandardError)
            {
                process.BeginErrorReadLine();
            }

            process.WaitForExit();

            return activemqPid;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "exception on RunProcess");
            return null;
        }
    }

    private async Task HealthCheckActiveMq()
    {
        bool isHealty = false;
        while (!isHealty)
        {
            try
            {
                logger.LogInformation($"embeded activemq health check starting");
                HttpClient healthCheckhttpClient = new()
                {
                    BaseAddress = new Uri(SystemSettings.RequestManagerOptions.EmbededActiveMqHealthCheckUrl),
                    Timeout = TimeSpan.FromMilliseconds(SystemSettings.RequestManagerOptions.EmbededActiveMqHealthCheckTimeout)
                };
                var base64Auth = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes($"{SystemSettings.RequestManagerOptions.EmbededActiveMqUiUsername}:{SystemSettings.RequestManagerOptions.EmbededActiveMqUiPassword}"));
                var requestMessage = new HttpRequestMessage();
                requestMessage.Method = HttpMethod.Get;
                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Basic", base64Auth);


                var res = await healthCheckhttpClient.SendAsync(requestMessage);
                var responseBody = await res.Content.ReadAsStringAsync();
                logger.LogInformation($"embeded activemq health check. status code: {res.StatusCode}, response: {responseBody}");

                if (res.StatusCode == System.Net.HttpStatusCode.OK)
                {
                    var healthCheckDto = responseBody.JsonDeserialize<ActiveMqHealthCheckDto>();
                    if (healthCheckDto != null && healthCheckDto.status == 200 && healthCheckDto.value.CurrentStatus.ToLower() == "good")
                    {
                        isHealty = true;
                        logger.LogInformation("embeded activemq is healthy");
                        QueueManagerService.StartDoWork();
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "HealthCheckActiveMq");
                await Task.Delay(TimeSpan.FromSeconds(1));
            }
        }

        if (bgHealthCheck != null && !bgHealthCheck.IsCompleted)
        {
            ctHealthCheck.Cancel();
            bgHealthCheck.Wait();
        }
    }
}


file class ActiveMqHealthCheckDto
{
    public Request request { get; set; }
    public Value value { get; set; }
    public int timestamp { get; set; }
    public int status { get; set; }
}

public class Request
{
    public string mbean { get; set; }
    public string type { get; set; }
}

public class Value
{
    public string CurrentStatus { get; set; }
}