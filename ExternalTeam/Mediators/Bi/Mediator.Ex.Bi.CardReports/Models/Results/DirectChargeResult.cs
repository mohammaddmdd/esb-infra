using Mediator.Ex.Bi.CardReports.Models.Responses;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Bi.CardReports.Models.Results
{
    public class DirectChargeResult : ResultData
    {
        [Description("شماره کارت")]
        public string CardNumber { get; set; }

        [Description("شماره همراه")]
        public string MobileNumber { get; set; }

        [Description("کد سازمان")]
        public string CompanyCode { get; set; }

        [Description("نام سازمان")]
        public string CompanyName { get; set; }


        internal static List<ResultData> Create(DirectChargeData[] directCharges)
        {
            if (directCharges == null || !directCharges.Any()) return null;
            
            var result = new List<ResultData>();
            foreach (var directCharge in directCharges)
            {
                result.Add(new DirectChargeResult
                {

                    Amount = directCharge.Amount,
                    CompanyCode = directCharge.BillOrganizationCode,
                    CompanyName = directCharge.BillOrganizationName,
                    CardNumber = directCharge.CardNumber,
                    IsSuccess = directCharge.IsSuccessName,
                    MobileNumber = directCharge.MobileNumber,
                    ReferenceNumber = directCharge.ReferenceNumber,
                    SequenceNumber = directCharge.SequenceNumber,
                    TerminalType = directCharge.TerminalTypeName,
                    TransactionDate = directCharge.TransactionDate,
                    TransactionType = directCharge.TransactionTypeName,
                });
            }
            return result;
        }
    }
}
