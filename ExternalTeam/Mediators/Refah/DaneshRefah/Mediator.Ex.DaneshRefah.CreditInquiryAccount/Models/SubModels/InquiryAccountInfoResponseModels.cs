using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.DaneshRefah.CreditInquiryAccount.Models.SubModels
{
    public class InquiryAccountInfoResponse
    {
        public string RefNumber { get; set; }

        public string ReceivedDate { get; set; }

        public string ReceivedTime { get; set; }

        public string SendDate { get; set; }

        public string SendTime { get; set; }

        public string AccountNo { get; set; }

        public string SayahCode { get; set; }

        public string CustomerId { get; set; }

        public string NationalId { get; set; }

        public string ShahabCode { get; set; }

        public string CustomerType { get; set; }

        public string AccountType { get; set; }

        public string AccountTypeTitle { get; set; }

        public string CustomerAccountRelationType { get; set; }

        public string AccountStatus { get; set; }

        public bool? CrdFlag { get; set; }

        public bool? DebFlag { get; set; }

        public string BranchId { get; set; }

        public string IbanValue { get; set; }

        public string Share { get; set; }

        public long? Balance { get; set; }

        public long? AvalBalance { get; set; }

        public bool? IsSpecial { get; set; }

        public bool? HasSupporter { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public static InquiryAccountInfoResponse Set(returnCreditInquiryAccountResponseServicesInquiryAccountInfoResponses response)
        {
            if (response is null)
                return null;

            return new InquiryAccountInfoResponse
            {
                AccountNo = response.accountNo,
                AccountStatus = response.accountStatus,
                AccountType = response.accountType,
                AccountTypeTitle = response.accountTypeTitle,
                AvalBalance = response.avalBalance.ToSafeLong(),
                Balance = response.balance.ToSafeLong(),
                BranchId = response.branchId,
                CrdFlag = response.crdFlag,
                DebFlag = response.debFlag,
                CustomerAccountRelationType = response.customerAccountRelationType,
                CustomerId = response.customerId,
                CustomerType = response.customerType,
                FirstName = response.firstName,
                HasSupporter = response.hasSupporter,
                IbanValue = response.ibanValue,
                IsSpecial = response.isSpecial,
                LastName = response.lastName,
                NationalId = response.nationalId,
                ReceivedDate = response.receivedDate,
                ReceivedTime = response.receivedTime,
                RefNumber = response.refNumber,
                SayahCode = response.sayahCode,
                SendDate = response.sendDate,
                SendTime = response.sendTime,
                ShahabCode = response.shahabCode,
                Share = response.share
            };
        }
    }    
}
