using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mediator.Ex.In.InquiryIbanCbi.Order
{
    public class ResponseModel
    {
        public ResponseModel()
        {
            AccountOwner = new List<AccountOwner>() { new AccountOwner() };
            RequestedIban = string.Empty;
            ReferenceNumber = string.Empty;
            AccountNumber = string.Empty;
            AccountStatus = string.Empty;
            AccountComment = string.Empty;
            PaymentCode = string.Empty;
            PaymentCodeValid = string.Empty;
        }

        public string RequestedIban { get; set; }
        public string ReferenceNumber { get; set; }
        public string AccountNumber { get; set; }
        public string AccountStatus { get; set; }
        public string AccountComment { get; set; }
        public List<AccountOwner> AccountOwner { get; set; }
        public string PaymentCode { get; set; }
        public string PaymentCodeValid { get; set; }

        internal static ResponseModel Set(RequestModel requestModel, string accountStatus)
        {
            return new ResponseModel()
            {
                RequestedIban = requestModel?.Iban ?? string.Empty,
                ReferenceNumber = requestModel?.ReferenceNumber ?? string.Empty,
                PaymentCode = requestModel?.PaymentCode ?? string.Empty,
                AccountStatus = accountStatus,
            };
        }

        internal static async Task<ResponseModel> SetAsync(RequestModel requestModel, string accountStatus, IRequestManager requestManager, string invalidParam)
        {
            var message = await requestManager.GetResultMessageByRsCode(3068);
            return new ResponseModel()
            {
                RequestedIban = requestModel?.Iban ?? string.Empty,
                ReferenceNumber = requestModel?.ReferenceNumber ?? string.Empty,
                PaymentCode = requestModel?.PaymentCode ?? string.Empty,
                AccountStatus = accountStatus,
                AccountComment = string.Format(message.FaMessage, invalidParam)
            };
        }
    }

    public class AccountOwner
    {
        public AccountOwner()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
