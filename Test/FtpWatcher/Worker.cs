using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace FtpWatcher
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IGitWatcherService gitWatcherService;
        private readonly IFtpWatcherService ftpWatcherService;

        public Worker(ILogger<Worker> logger,
            IGitWatcherService gitWatcherService,
            IFtpWatcherService ftpWatcherService)
        {
            _logger = logger;
            this.gitWatcherService = gitWatcherService;
            this.ftpWatcherService = ftpWatcherService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            ServicePointManager.ServerCertificateValidationCallback += (sender, certificate, chain, sslPolicyErrors) => true;

            _logger.LogInformation("Service started");


            while (!stoppingToken.IsCancellationRequested)
            {
                await gitWatcherService.DoWork();
                await ftpWatcherService.DoWork();
                await Task.Delay(10000, stoppingToken);
            }


            _logger.LogInformation("Service stopped");

        }
    }
}
