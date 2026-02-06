namespace ServiceBus.ApiGateway.BTM.Models
{
    
    public class InquiryResultDataModel : ResultModel
    {
        public string FileName { get; set; }
        public string DateTime { get; set; }
        public string CustomerNumber { get; set; }
        public string State { get; set; }
        public string Description { get; set; }
        public string LineCount { get; set; }
        public string TotalAmount { get; set; }
        public string TotalCommissionACHAmount { get; set; }
        public string TotalCommissionSatnaAmount { get; set; }
        
    }

    public class InquiryErrorResultDataModel : ResultModel
    {
        public string ErrorFilePath { get; set; }
        public long? ErrorFileSize { get; set; }

        
    }
}
