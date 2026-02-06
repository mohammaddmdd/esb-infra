using Mediator.Ex.Sso.Sign.Order.Enums;
using Mediator.Ex.Chakad.ChequeIssue.Order.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sso.Sign.Order.Models.SubModels
{
    public class OutputSign
    {
        public string Cms { get; set; }

        public int SigningStatus { get; set; }

        public string SignerShahabId { get; set; }

        public int TokenType { get; set; }

        public string SignerOrganizationShahabId { get; set; }

        public int LegalStamp { get; set; }

        public string SignDate { get; set; }

        public static OutputSign Set(InputRequest inputRequest, string signerShahabId, string signerOrganizationShahabId)
        {
            if (inputRequest == null)
                return null;

            return new OutputSign()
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
