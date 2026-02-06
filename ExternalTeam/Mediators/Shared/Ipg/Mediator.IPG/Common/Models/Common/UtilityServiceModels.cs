using System;
using System.Collections.Generic;


namespace Fanap.IPG.Common.Models.Common
{
    public class UtilityServiceModels
    {
        public class GetSettingsInputParams
        {
            public string ProjectName { get; set; }
            public bool ForInitialize{ get; set; }
            public List<IPGApplication.ConfigSetting> ConfigSettings { get; set; }
        }

        public class GetChangeStateInputParams
        {
            public string ProjectName { get; set; }
            public string ChangeType{ get; set; }
            public DateTime CurrentVersionDate { get; set; }
        }

        public class GetDictionaryMessageResponse
        {
            public string Code { get; set; }
            public string EnMessage{ get; set; }
            public string FaMessage { get; set; }
            public int? Type { get; set; }
            public string Description { get; set; }
        }


        public class ApplicationDetail
        {
            public string AppName { get; set; }
            public string AppState { get; set; }
            public string PoolName { get; set; }
            public string PoolState { get; set; }
            public double? MemoryUsage { get; set; }
        }

        public class LogHelper
        {
            public long LogId { get; set; }
            public int? TermID { get; set; }
            public int? MerchID { get; set; }
            public DateTime? ActionDate { get; set; }
            public string FaMessage { get; set; }
            public string Data { get; set; }
            public string ExceptionData { get; set; }
            public byte ExceptionType { get; set; }
            public byte Source { get; set; }
            public long ParentLogId { get; set; }
            public byte ActivityType { get; set; }
            public DateTime? ReceiveDate { get; set; }
            public DateTime? SendDate { get; set; }
            public int? RsCode { get; set; }
        }
    }
}
