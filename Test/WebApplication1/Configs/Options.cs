 

namespace WebApplication1.Configs
{
    public class Options
    {
        public JobConfiguration Job { get; set; }
       
    }

    public class JobConfiguration
    {
        public PayaPaymentOrder PayaPaymentOrder { get; set; }
    }

    
    public class PayaPaymentOrder
    {
        public bool Enabled { get; set; }

        private int _interval;

        public DateTime StartTime { get; set; }
        public int Interval
        {
            get => _interval * 1000;
            set => _interval = value;
        }
        public int MaxTryCount { get; set; }
        public TimeSpan MaxJobDurationTime { get; set; }

        //localPath 
        public string DestinationPath { get; set; }
        public string DatabaseAddress { get; set; }
        public int ConnectionTimeOut { get; set; }
        public int ExecuteQueryMaxRetryCount { get; set; }
        public bool UseSingletonConnection { get; set; }
        public string IpAddress { get; set; }
        public BulkInsertConfigurations BulkInsertConfigurations { get; set; }
        public List<int> StandardProccessFailedCodes { get; set; }
        //public string SqlLoaderUser { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        
    }
    public class BulkInsertConfigurations
    {
        public int WaitTime { get; set; }
        public bool CreateNoWindow { get; set; }
        public bool UseShellExecute { get; set; }
        public bool RedirectStandardError { get; set; }
        public bool RedirectStandardOutput { get; set; }
    }
    
    
}
