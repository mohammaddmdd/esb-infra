using ServiceBus.ApiGateway.BTM.JobBases;

namespace ServiceBus.ApiGateway.BTM.AsyncInquiries.Jobs;

public class AsyncInquiryOptions : IJobOptions
{
    public bool JobEnabled { get; set; }
    public string JobName { get; set; }
    public string SymmetricKey { get; set; }
    public int Interval { get; set; }
    public int FetchDbInquiryRows { get; set; }
    public int FetchDbInquiryDetailRows { get; set; }
}

public class AsyncInquiryRegisterFileOptions : IJobOptions
{
    public bool JobEnabled { get; set; }
    public string JobName { get; set; }
    public int Interval { get; set; }
    public string SftpIp { get; set; }
    public int SftpPort { get; set; }
    public string SftpUsername { get; set; }
    public string SftpPassword { get; set; }
    public string SftpFilesPath { get; set; }
    public int BatchCountSaving { get; set; }
}