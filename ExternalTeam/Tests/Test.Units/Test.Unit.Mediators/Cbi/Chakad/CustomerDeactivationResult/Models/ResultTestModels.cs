using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models
{
    public class ResultTest
    {
        public int TokenType { get; set; }
        public CustomerResultTest Customer { get; set; }
        public OrganizationResultTest Organization { get; set; }
        public int LegalStamp { get; set; }
        public string BankCode { get; set; }
        public string RequestDateTime { get; set; }
        public static ResultTest Create(CustomerResultTest customer, OrganizationResultTest organization, InputRequestTest inputRequest, string bankId)
        {
            if (customer == null || inputRequest == null) return null;

            return new ResultTest
            {
                TokenType = inputRequest.TokenType,
                Customer = customer,
                Organization = organization,
                LegalStamp = string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode) ? 0 : 1,
                BankCode = bankId.Substring(bankId.Length - 2, 2),
                RequestDateTime = PersianDateTimeHelper.Now.ToString("yyyyMMddHHmmss"),
            };
        }
    }
}
