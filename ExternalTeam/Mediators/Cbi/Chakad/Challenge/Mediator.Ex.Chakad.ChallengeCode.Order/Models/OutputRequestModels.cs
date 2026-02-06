using Mediator.Ex.Chakad.ChallengeCode.Order.Models.SubModels;
using Mediator.Ex.Chakad.ChallengeCode.Order.Shares;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Chakad.ChallengeCode.Order.Models
{

    public class OutputRequest
    {
        public int TokenType { get; set; }
        public int RequestType { get; set; }
        public CustomerChallengeCode Customer { get; set; }
        public OrganizationChallengeCode Organization { get; set; }
        public int LegalStamp { get; set; }
        public string BankCode { get; set; }
        public string MobileNumber { get; set; }
        public string SimlessIdentifier { get; set; }
        public string RequestDateTime { get; set; }        

        public static OutputRequest Create(InputRequest inputRequest, CustomerChallengeCode customer, OrganizationChallengeCode organization, string cellPhoneNumber, string bankId)
        {
            if (inputRequest == null || customer == null) return null;
            return new OutputRequest
            {
                BankCode = bankId.ToSafeInt().ToString(),
                Customer = customer,
                Organization = organization,
                TokenType = inputRequest.TokenType,
                RequestType = inputRequest.RequestType,
                LegalStamp = !string.IsNullOrWhiteSpace(inputRequest.CustomerNationalCode) && !string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode)
                ? (int)LegalStampType.LegalProfile
                : (int)LegalStampType.RealProfile,
                MobileNumber = cellPhoneNumber,
                RequestDateTime = PersianDateTimeHelper.Now.ToString(MediatorConst.DateFormat),
                SimlessIdentifier = inputRequest.SimlessIdentifier,
            };
        }
    }
}
