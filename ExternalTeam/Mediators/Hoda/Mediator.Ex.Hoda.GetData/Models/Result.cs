using System.ComponentModel;
using System.Collections.Generic;
using Mediator.Ex.Hoda.GetData.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Ex.Hoda.GetData.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResultData ResultData { get; set; }

        internal static Result Create(Message message, Response response)
        {
            return new Result
            {
                RsCode = message.RsCode,
                Message = message.FaMessage,
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                ResultData = message.RsCode == (int)RsCodeType.SuccessResult
                ? ResultData.Create(response)
                : null
            };
        }
    }

    public class ResultData
    {
        public PayLoadResult PayLoad { get; set; }

        internal static ResultData Create(Response response)
        {
            if (response == null) return null;

            return new ResultData
            {
                PayLoad = PayLoadResult.Create(response.PayLoad)
            };
        }
    }

    public class PayLoadResult
    {
        [Description("نام")]
        public string Name { get; set; }

        [Description("نام خانوادگی")]
        public string Family { get; set; }

        [Description("شماره ملّی")]
        public long? Nin { get; set; }

        [Description("نام پدر")]
        public string FatherName { get; set; }

        [Description("وضعیت حیات")]
        public int? Alive { get; set; }

        [Description("محل تولد")]
        public string City { get; set; }

        [Description("تاریخ تولد")]
        public long? Birthdate { get; set; }

        [Description("جنسیت")]
        public int? Gender { get; set; }

        [Description("شماره تلفن همراه")]
        public string Mobile { get; set; }

        [Description("توكن اقلام هویتی")]
        public string IdentityAssertion { get; set; }


        internal static PayLoadResult Create(PayLoad payLoad)
        {
            if (payLoad == null) return null;

            return new PayLoadResult
            {
                Nin = payLoad.Nin,
                City = payLoad.City,
                Name = payLoad.Name,
                Alive = payLoad.Alive,
                Family = payLoad.Family,
                Gender = payLoad.Gender,
                Mobile = payLoad.Mobile,
                Birthdate = payLoad.Birthdate,
                FatherName = payLoad.FatherName,
                IdentityAssertion = payLoad.IdentityAssertion,
            };
        }
    }
}
