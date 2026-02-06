using System.Linq;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Shared;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Helpers;
using Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Enums;

namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models
{
    public class InputRequest
    {
        public string LetterNumber { get; set; }
        public Organizations Organization { get; set; }
        public string AccountNumber { get; set; }
        public PersonTypes PersonType { get; set; }
        public string PersonCode { get; set; }
        public bool IsReal { get; set; }
        public decimal? BlockAmount { get; set; }

        internal async Task Validate(IRequestManager requestManager, Results.GetAccountInfoResult getaccountInfoResult)
        {
            var accountOwnershipTypeCode = getaccountInfoResult.ResultData.AccountOwnershipType.Code.GetValueOrDefault();
            if (!(accountOwnershipTypeCode == (int)PersonType))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.InvalidPersonTypeAccountType);

            if (string.IsNullOrEmpty(PersonCode) || PersonCode.Any(char.IsLetter)
             || (PersonCode.Length != 10 && PersonType == PersonTypes.RealPerson)
             || (PersonCode.Length != 11 && PersonType == PersonTypes.LegalPerson)
             || (PersonCode.Length != 13 && PersonType == PersonTypes.ForeignPerson)
             || (PersonCode.Length != 13 && PersonType == PersonTypes.ForeignLegalPerson))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.InvalidPersonCode);          
        }
    }
}
