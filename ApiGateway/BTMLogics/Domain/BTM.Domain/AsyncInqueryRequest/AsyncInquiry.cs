using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTM.Domain.AsyncInqueryRequest
{
    public class AsyncInquiry
    {
        [Key]
        public string TrackerId { get; set; }
        public int State { get; set; } //Pending = 0, Compelete = 1, Inprogress=2, WaitingForRegisterFiles=3, FaildFileRegistartion=4
        public DateTime RegistrationDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public string CallbackUrl { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public string ExecutorZone { get; set; }
        public int ModuleApiId { get; set; }
        public int MaxTryTime { get; set; } //second
        public string RetryableRsCodes { get; set; }
        public string AsyncQAddress { get; set; }
        public string QueueRequest { get; set; }
        public string FileErrorResponse { get; set; }
        public virtual List<AsyncInquiryDetail> AsyncInquiryDetails { get; set; }
        public virtual List<AsyncInquiryFile> AsyncInquiryFiles { get; set; }
    }

    public class AsyncInquiryDetail
    {
        [Key]
        public long Id { get; set; }
        public int RefId { get; set; }
        public string RequestBody { get; set; }
        public DateTime? ResponseDate { get; set; }
        public string? ResponseBody { get; set; }
        public int? RsCode { get; set; }
        public bool IsCompleted { get; set; }
        public int RetryCount { get; set; }
        public DateTime LastTryTime { get; set; }
        public DateTime UpdateDate { get; set; }
        [ForeignKey("AsyncInquiryId")]
        public virtual AsyncInquiry AsyncInquiry { get; set; }
    }

    public class AsyncInquiryFile
    {
        [Key]
        public long Id { get; set; }
        public string Path { get; set; }
        public int State { get; set; } //Pending = 0, Compelete = 1
        public DateTime UpdateDate { get; set; }
        [ForeignKey("AsyncInquiryId")]
        public virtual AsyncInquiry AsyncInquiry { get; set; }
    }
}
