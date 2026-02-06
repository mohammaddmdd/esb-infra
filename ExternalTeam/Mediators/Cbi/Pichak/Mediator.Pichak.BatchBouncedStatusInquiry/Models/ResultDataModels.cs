using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Pichak.BatchBouncedStatusInquiry.Models
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultCustomerInfo> CustomerInfo { get; set; }

        public static ResultData Set(string requestTraceId, Response pichakResponse)
        {
            if (pichakResponse == null)
                return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId,
                CustomerInfo=pichakResponse.CustomerInfo?.Select(ResultCustomerInfo.Set).ToList()
            };
        }

        public static ResultData Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId
            };
        }
    }
    
    public class ResultCustomerInfo
    {
        [Description("طلاعات هویتی مشتری")]        
        public ResultCustomer Customer { get; set; }

        [Description("اطلاعات چک های برگشتی")]        
        public ResultBounced Bounced { get; set; }

        [Description("اطلاعات چک های رفع سوء اثر شده")]        
        public ResultCleared Cleared { get; set; }

        [Description("طلاعات چک های منطبق با ماده 14")]        
        public ResultOnGoing OnGoing { get; set; }

        public static ResultCustomerInfo Set(ResponseCustomerInfo responseCustomerInfo)
        {
            if (responseCustomerInfo == null) return null;

            return new ResultCustomerInfo
            {
                Customer= ResultCustomer.Set(responseCustomerInfo.Customer),
                Bounced= ResultBounced.Set(responseCustomerInfo.Bounced),
                Cleared = ResultCleared.Set(responseCustomerInfo.Cleared),
                OnGoing = ResultOnGoing.Set(responseCustomerInfo.OnGoing),
            };
        }
    }

    public class ResultCustomer
    {
        [Description("کد شناسایی مشتری")]        
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]        
        public int IdType { get; set; }

        internal static ResultCustomer Set(ResponseCustomer responseCustomer)
        {
            if (responseCustomer == null) return null;

            return new ResultCustomer { IdCode = responseCustomer.IdCode, IdType = responseCustomer.IdType };
        }
    }

    public class BaseResultObject
    {
        [Description("جمع مبلغ")]        
        public decimal? Sum { get; set; }
    }

    public class ResultBounced : BaseResultObject
    {
        public static ResultBounced Set(ResponseBounced responseBounced)
        {
            if (responseBounced == null) return null;

            return new ResultBounced { Sum = responseBounced.Sum };
        }
    }

    public class ResultCleared : BaseResultObject
    {
        public static ResultCleared Set(ResponseCleared responseCleared)
        {
            if (responseCleared == null) return null;

            return new ResultCleared { Sum = responseCleared.Sum };
        }
    }

    public class ResultOnGoing : BaseResultObject
    {
        public static ResultOnGoing Set(ResponseOnGoing responseOnGoing)
        {
            if (responseOnGoing == null) return null;

            return new ResultOnGoing { Sum = responseOnGoing.Sum };
        }
    }
}
