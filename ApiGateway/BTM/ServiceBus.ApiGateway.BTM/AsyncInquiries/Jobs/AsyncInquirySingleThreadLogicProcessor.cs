using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Configs;
using ServiceBus.ApiGateway.BTM.JobBases.SingleThreadProcessors;
using ServiceBus.ApiGateway.BTM.Notifications.Jobs;

namespace ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs;

public class AsyncInquirySingleThreadLogicProcessor : SingleThreadProcessor<AsyncInquiryOptions>
{
    public AsyncInquirySingleThreadLogicProcessor(IServiceProvider services, ILogger<AsyncInquirySingleThreadLogicProcessor> logger, Options options)
       : base(services, logger)
    {
        ServiceOptions = new AsyncInquiryOptions
        {
            JobEnabled = options.Job.AsyncInquiry.Enabled,
            JobName = AsyncInquiryJob.JobName,
            SymmetricKey = options.Esb.SymmetricKey,
            Interval = options.Job.AsyncInquiry.Interval,
            FetchDbInquiryDetailRows = options.Job.AsyncInquiry.FetchDbInquiryDetailRows,
            FetchDbInquiryRows = options.Job.AsyncInquiry.FetchDbInquiryRows,
        };

        JobName = AsyncInquiryJob.JobName;
    }
}

public class AsyncInquiryRegisterFileSingleThreadLogicProcessor : SingleThreadProcessor<AsyncInquiryRegisterFileOptions>
{
    public AsyncInquiryRegisterFileSingleThreadLogicProcessor(IServiceProvider services, ILogger<AsyncInquiryRegisterFileSingleThreadLogicProcessor> logger, Options options)
       : base(services, logger)
    {
        ServiceOptions = new AsyncInquiryRegisterFileOptions
        {
            JobEnabled = options.Job.AsyncInquiry.Enabled,
            JobName = AsyncInquiryRegisterFileJob.JobName,
            Interval = options.Job.AsyncInquiry.Interval,
            SftpIp = options.Job.AsyncInquiry.SftpIp,
            SftpPort = options.Job.AsyncInquiry.SftpPort,
            SftpUsername = options.Job.AsyncInquiry.SftpUsername,
            SftpPassword = options.Job.AsyncInquiry.SftpPassword,
            SftpFilesPath = options.Job.AsyncInquiry.SftpFilesPath,
            BatchCountSaving = options.Job.AsyncInquiry.BatchCountSaving,
        };

        JobName = AsyncInquiryRegisterFileJob.JobName;
    }
}