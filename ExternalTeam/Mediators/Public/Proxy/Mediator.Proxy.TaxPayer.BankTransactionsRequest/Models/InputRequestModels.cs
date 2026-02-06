using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels;
using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System;
using Microsoft.Extensions.Logging;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models
{
    public class InputRequest
    {
        /// <summary>
        ///تعداد کل رکوردهای موجود در هر بسته
        /// </summary>        
        public long? Bs { get; set; }

        /// <summary>
        /// تاریخ شمسی ابلاغ درخواست استعلام اطلاعات
        /// </summary>
        public string Nd { get; set; }

        /// <summary>
        /// تاریخ شمسی حداکثر مهلت قانونی ارسال اطلاعات ریزتراکن شهای ابلاغ شده
        /// </summary>
        public string Dd { get; set; }

        /// <summary>
        /// لیست اقلام داده ها 
        /// </summary>
        public List<DataInputRequest> Data { get; set; }

        public Dictionary<long, string> Validate(ILogger logger)
        {
            var errorList = new Dictionary<long, string>();
            if (Bs is null)
            {
                logger.LogWarning($"Bs Is Null - ErrorCode:{(int)TaxRsCodeType.UnknownError}");
                errorList.Add((int)TaxRsCodeType.UnknownError, "خطای ناشناخته");
            }            

            if (string.IsNullOrWhiteSpace(Nd))
                errorList.Add((int)TaxRsCodeType.NdParamIsRequired, "پارامتر nd الزامی است.");

            else if (!Nd.IsPersianDateValid(out _) || !Nd.Contains('/') || Nd.Count(x => x == '/') != 2)
                errorList.Add((int)TaxRsCodeType.InvalidNdParam, "مقدار پارامتر nd نامعتبر است.");

            if (string.IsNullOrWhiteSpace(Dd))
                errorList.Add((int)TaxRsCodeType.DdParamIsRequired, "پارامتر dd الزامی است.");

            else if (!Dd.IsPersianDateValid(out _) || !Dd.Contains('/') || Dd.Count(x => x == '/') != 2)
                errorList.Add((int)TaxRsCodeType.InvalidDdParam, "مقدار پارامتر dd نامعتبر است");

            if (!errorList.Any(c => c.Value.Contains("dd") || c.Value.Contains("nd")))
            {
                var ndDate = DateTime.Parse(Nd.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy-MM-dd"));
                var ddDate = DateTime.Parse(Dd.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy-MM-dd"));
                if (ndDate > ddDate)
                    errorList.Add((int)TaxRsCodeType.NdBiggerThanDd, "تاریخ nd می بایست قبل از تاریخ dd باشد.");
            }

            if (Data is null || !Data.Any())
            {
                logger.LogWarning($"Data Is Null Or ZeroCount - ErrorCode:{(int)TaxRsCodeType.UnknownError}");
                errorList.Add((int)TaxRsCodeType.UnknownError, "خطای ناشناخته");
            }
            else if (Bs != Data.Count)
            {
                logger.LogWarning($"Bs Is Not Equal Count Of Data - ErrorCode:{(int)TaxRsCodeType.UnknownError}");
                errorList.Add((int)TaxRsCodeType.UnknownError, "خطای ناشناخته");
            }

            return errorList;
        }
    }
}
