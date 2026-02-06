using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Chakad.CustomerDeactivation.Result.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Result.Models
{
    public class Result
    {
        public int TokenType { get; set; }
        public CustomerResult Customer { get; set; }
        public OrganizationResult Organization { get; set; }
        public int LegalStamp { get; set; }
        public string BankCode { get; set; }
        public string RequestDateTime { get; set; }
        public static Result Create(CustomerResult customer, OrganizationResult organization, InputRequest inputRequest, string bankId)
        {
            if (customer == null || inputRequest == null) return null;

            return new Result
            {
                TokenType = inputRequest.TokenType,
                Customer = customer,
                Organization = organization,
                LegalStamp = string.IsNullOrWhiteSpace(inputRequest.OrganizationNationalCode) ? 0 : 1,
                BankCode = bankId.ToSafeInt().ToString(),
                RequestDateTime = PersianDateTimeHelper.Now.ToString("yyyyMMddHHmmss"),
            };
        }
    }
}
