using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Pichak.TransfersChain.Models
{
    public class ResultData
    {
        public string RequestTraceId { get; set; }

        [Description("اطلاعات هویتی افراد موجود در زنجیره انتقالات")]
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ResultChain> Chain { get; set; }

        public static ResultData Set(string requestTraceId,Response response)
        {
            if (response==null) return null;

            return new ResultData
            {
                RequestTraceId = requestTraceId,
                Chain=response.Chain?.Select(ResultChain.Set).ToList()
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

    public class ResultChain
    {
        [Description("اطلاعات هویتی فرد/افراد موجود در یک زنجیره")]
        public List<ResultCustomer> Customers { get; set; }

        [Description("نوع شخص")]
        public int? RoleType { get; set; }

        public static ResultChain Set(ResponseChain responseChain)
        {
            if (responseChain == null) return null;

            return new ResultChain
            {
                Customers=responseChain?.Customers?.Select(ResultCustomer.Set).ToList(),
                RoleType=responseChain.RoleType
            };
        }
    }

    public class ResultCustomer
    {
        [Description("نام مشتری ذینفع در زنجیره انتقالات چک")]
        public string Name { get; set; }

        [Description("کد شهاب مشتری ذینفع در زنجیره")]
        public string ShahabId { get; set; }

        [Description("کد شناسایی دارنده چک")]
        public string IdCode { get; set; }

        [Description("نوع کد شناسایی")]
        public int? IdType { get; set; }

        public static ResultCustomer Set(ResponseCustomer responseCustomer)
        {
            if (responseCustomer == null) return null;

            return new ResultCustomer
            {
                Name=responseCustomer.Name?.Trim(),
                ShahabId=responseCustomer.ShahabId,
                IdCode=responseCustomer.IdCode,
                IdType=responseCustomer.IdType
            };
        }
    }
}
