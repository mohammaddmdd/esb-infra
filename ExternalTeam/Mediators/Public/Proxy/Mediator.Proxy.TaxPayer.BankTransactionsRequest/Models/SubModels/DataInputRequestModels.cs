using Mediator.Proxy.TaxPayer.BankTransactionsRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Linq;
using System;

namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels
{
    public class DataInputRequest
    {
        /// <summary>
        /// شماره ردیف اطلاعات در هر بسته
        /// </summary>
        public long? Id { get; set; }
        /// <summary>
        /// تاریخ شروع بازه استعلامی
        /// </summary>
        public string Fr { get; set; }

        /// <summary>
        /// تاریخ پایان بازه استعلامی
        /// </summary>
        public string To { get; set; }

        /// <summary>
        /// شناسه مودی
        /// </summary>
        public string Nid { get; set; }

        /// <summary>
        /// نام و نام خانوادگی
        /// </summary>
        public string Nf { get; set; }

        /// <summary>
        /// نوع شخص
        /// </summary>
        public string Pt { get; set; }

        public Dictionary<long, string> ValidateDetailData()
        {
            var errorList = new Dictionary<long, string>();

            if (Id is null)
                errorList.Add((int)TaxRsCodeType.IdIsRequired, "پارامتر id الزامی است .");
            else if (Id < 1)
                errorList.Add((int)TaxRsCodeType.InvalidId, "مقدار پارامتر id نامعتبر است.");

            if (string.IsNullOrWhiteSpace(Fr))
                errorList.Add((int)TaxRsCodeType.FrIsRequired, "پارامتر fr الزامی است.");
            else if (!Fr.IsPersianDateValid(out _) || !Fr.Contains("/") || Fr.Count(x => x == '/') != 2)
                errorList.Add((int)TaxRsCodeType.InvalidFr, "مقدار پارامتر fr نامعتبر است .");

            if (string.IsNullOrWhiteSpace(To))
                errorList.Add((int)TaxRsCodeType.ToIsRequired, "پارامتر to الزامی است");
            else if (!To.IsPersianDateValid(out _) || !To.Contains("/") || To.Count(x => x == '/') != 2)
                errorList.Add((int)TaxRsCodeType.InvalidTo, "مقدار پارامتر to نامعتبر است.");

            if (!errorList.Any(c => c.Value.Contains("fr") || c.Value.Contains("to")))
            {
                var frDate = DateTime.Parse(Fr.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy-MM-dd"));
                var toDate = DateTime.Parse(To.ToGregorianDateTimeStringWithFormat("yyyy/MM/dd", "yyyy-MM-dd"));
                if (frDate > toDate)
                    errorList.Add((int)TaxRsCodeType.FrBiggerThanTo, "تاریخ fr می بایست قبل از تاریخ to باشد .");
            }

            if (string.IsNullOrWhiteSpace(Nid))
                errorList.Add((int)TaxRsCodeType.NidRequired, "پارامتر nid الزامی است");
            else if (Nid.Length < 6 || Nid.Length > 12)
                errorList.Add((int)TaxRsCodeType.InvalidNid, "مقدار پارامتر nid نامعتبر است.");

            if (string.IsNullOrWhiteSpace(Nf))
                errorList.Add((int)TaxRsCodeType.NfRequired, "پارامتر nf الزامی است.");

            if (string.IsNullOrWhiteSpace(Pt))
                errorList.Add((int)TaxRsCodeType.PtRequired, "پارامتر pt الزامی است");
            else
            {
                var isNumber = long.TryParse(Pt, out long _number);
                if (!isNumber || _number < 1 || _number > 4)
                    errorList.Add((int)TaxRsCodeType.InvalidPt, "مقدار پارامتر pt نامعتبر است.");
            }

            return errorList;
        }
    }
}
