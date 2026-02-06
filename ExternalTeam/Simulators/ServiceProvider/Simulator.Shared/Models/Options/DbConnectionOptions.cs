using System;
using System.Collections.Generic;
using System.Text;

namespace Simulator.Shared.Models.Options
{
    public class DbConnectionOptions
    {
        public int SleepRetryConnectionTime { get; set; }
        public string ESBTrustConnectionName { get; set; }
        public int InquiryTrxTimeOutCommand { get; set; }
        public int InquiryTrxMaxRetryCountExecute { get; set; }
        public string ESBTrustDbKind { get; set; }
        public bool ESBTrustConnectionIsSingleton { get; set; }
        public List<ConnectionModel> SqlConnections { get; set; }        
    }

    public class ConnectionModel
    {
        public string Name { get; set; }
        public string ConnectionString { get; set; }
    }
}
