using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Deployment.NCU;

public enum NodeType
{
    Esb,
    Proxy,
    Btm,
    Bts,
    DashboardApi,
    DashboardUi,
    Pms,
    Fms,
    Dcs,
    ADA,
    Tms,
    Ims
}

public enum RequestType
{
    Http,
    Queue,
    Event,
    Db,
    Mail,
    Ftp,
    Job
}

//public enum RequestType
//{
//    UnKnown,

//    Esb_Http,
//    Esb_IncommingQueue,
//    Esb_Kafka,

//    Btm_Transactions,
//    Btm_TransactionsSync,
//    Btm_BtmException,
//    Btm_ReverseTransactions,
//    Btm_ReverseJobs,
//    Btm_Ard

//}

