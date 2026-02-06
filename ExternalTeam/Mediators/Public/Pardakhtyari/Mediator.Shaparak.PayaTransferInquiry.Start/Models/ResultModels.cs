using Newtonsoft.Json;
using System.Collections.Generic;
using Mediator.Shaparak.PayaTransferInquiry.Start.Models.SubModels;
using System.Linq;

namespace Mediator.Shaparak.PayaTransferInquiry.Start.Models
{
    public class EsbResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public static EsbResult Create(int rscode, bool isSuccess, string message)
        {
            return new EsbResult
            {
                IsSuccess = isSuccess,
                RsCode = rscode,
                Message = message
            };
        }
    }
    
    public class UnsuccessResult
    {
        [JsonProperty("errors")]
        public List<ErrorResult> Errors { get; set; }
        public static UnsuccessResult Create(List<ErrorResult> errorResults)
        {
            return new UnsuccessResult
            {
                Errors = errorResults
            };
        }
    }


}
