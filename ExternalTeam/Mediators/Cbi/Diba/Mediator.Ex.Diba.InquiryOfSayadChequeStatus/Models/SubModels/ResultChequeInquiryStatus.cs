using System.Collections.Generic;
using System.Linq;

namespace Mediator.Ex.Diba.InquiryOfSayadChequeStatus.Models.SubModels
{
    public class ResultChequeInquiryStatus
    {
        public string IBAN { get; set; }
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public string BranchCode { get; set; }
        public List<ResultPersonInquiryStatus> AccountOwnerInquiryStatus { get; set; }

        public static ResultChequeInquiryStatus Set(ResponseChequeInquiryStatus inquiryStatus)
        {
            if (inquiryStatus.BranchCode == null && inquiryStatus.BankCode == null && inquiryStatus.BankName == null && inquiryStatus.IBAN == null && inquiryStatus.AccountOwnerInquiryStatus == null)
                return null;

            return new ResultChequeInquiryStatus
            {
                AccountOwnerInquiryStatus = inquiryStatus.AccountOwnerInquiryStatus != null && inquiryStatus.AccountOwnerInquiryStatus.Any() ?
                    inquiryStatus.AccountOwnerInquiryStatus.Select(ResultPersonInquiryStatus.Set).ToList() : null,
                BankCode = inquiryStatus.BankCode,
                BankName = inquiryStatus.BankName,
                BranchCode = inquiryStatus.BranchCode,
                IBAN = inquiryStatus.IBAN
            };
        }
    }
    public class ResultPersonInquiryStatus
    {
        public string Name { get; set; }
        public string LastUpdate { get; set; }
        public string Status { get; set; }

        public static ResultPersonInquiryStatus Set(ResponsePersonInquiryStatus responsePeopleInquiryStatus)
        {
            if (responsePeopleInquiryStatus == null)
                return null;

            return new ResultPersonInquiryStatus
            {
                LastUpdate = responsePeopleInquiryStatus.LastUpdate,
                Name = responsePeopleInquiryStatus.Name,
                Status = responsePeopleInquiryStatus.Status
            };
        }
    }
}
