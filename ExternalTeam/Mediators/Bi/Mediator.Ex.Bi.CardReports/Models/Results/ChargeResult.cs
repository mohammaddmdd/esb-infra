using Mediator.Ex.Bi.CardReports.Models.Responses;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Bi.CardReports.Models.Results
{
    public class ChargeResult : ResultData
    {

        [Description("شماره کارت")]
        public string CardNumber { get; set; }

        [Description("رمز شارژ")]
        public string PinCharge { get; set; }

        [Description("کد سازمان")]
        public string CompanyCode { get; set; }

        [Description("نام سازمان")]
        public string CompanyName { get; set; }

        [Description("شماره همراه")]
        public string MobileNumber { get; set; }


        public static List<ResultData> Create(ChargeData[] charges)
        {
            if (charges == null || !charges.Any()) return null;
            var result = new List<ResultData>();
            foreach (var charge in charges)
            {
                result.Add(new ChargeResult
                {
                    Amount = charge.Amount,
                    CompanyCode = charge.BillOrganizationCode,
                    CompanyName = charge.BillOrganizationName,
                    CardNumber = charge.CardNumber,
                    PinCharge = charge.Charge,
                    IsSuccess = charge.IsSuccessName,
                    MobileNumber = charge.MobileNumber,
                    ReferenceNumber = charge.ReferenceNumber,
                    SequenceNumber = charge.SequenceNumber,
                    TerminalType = charge.TerminalTypeName,
                    TransactionDate = charge.TransactionDate,
                    TransactionType = charge.TransactionTypeName
                });
            }
            return result;

        }
    }
}
