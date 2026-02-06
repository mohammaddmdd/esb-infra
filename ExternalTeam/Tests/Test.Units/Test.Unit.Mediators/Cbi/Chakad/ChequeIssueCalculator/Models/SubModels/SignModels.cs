using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Enums;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels
{
    public class OutputSignTest
    {
        public string Cms { get; set; }

        public int SigningStatus { get; set; }

        public string SignerShahabId { get; set; }

        public int TokenType { get; set; }

        public string SignerOrganizationShahabId { get; set; }

        public int LegalStamp { get; set; }

        public string SignDate { get; set; }

        public static OutputSignTest Set(InputRequestTest inputRequest, string signerShahabId, string signerOrganizationShahabId)
        {
            if (inputRequest == null)
                return null;

            return new OutputSignTest()
            {
                TokenType = inputRequest.SignTokenType,
                SigningStatus = inputRequest.SigningStatus,
                SignerOrganizationShahabId = signerOrganizationShahabId,
                SignerShahabId = signerShahabId,
                LegalStamp = string.IsNullOrWhiteSpace(inputRequest.SignerOrganizationNationalCode) ? (int)LegalStampType.RealProfile : (int)LegalStampType.LegalProfile,
                SignDate = PersianDateTimeHelper.Now.ToString("yyyyMMddHHmmss")
            };
        }
    }
}
