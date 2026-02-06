
namespace Core.Paya.Shared.ConfigModels
{
    public class ESBConfig
    {
        public string ESBApiKey { get; set; }
        public ESBQueue ESBQueue { get; set; }
        public ESBPayaService ESBPayaService { get; set; }
    }

    public class ESBQueue
    {
        public string SessionName { get; set; }
        public string WriteQueue { get; set; }
        public string ReadQueue { get; set; }
        public int TimeToLive { get; set; }
        public int TimeOut { get; set; }
        public int ConsumerConcurrentCount { get; set; }
        public bool EnableTtl { get; set; }
    }

    public class ESBPayaService
    {
        public string Url { get; set; }
    }
}
