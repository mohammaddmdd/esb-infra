using System.Linq;
using System.ComponentModel;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Shared;
using Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Dgt.Ahkam.AccountInquiry.Result.Models
{
    public class InputRequest
    {
        [Description("کد مرجع درخواست کننده")]
        public string Organization { get; set; }

        [Description("شماره نامه مسدودی")]
        public string LetterNumber { get; set; }

        [Description("شماره حساب بصورت شبا")]
        public string AccountNumber { get; set; }

        [Description("نوع فرد")]
        public string PersonType { get; set; }

        [Description("شناسه فرد")]
        public string PersonCode { get; set; }

        [Description("درخواست واقعی/درخواست آزمایشی")]
        public bool IsReal { get; set; }

        [Description("مبلغ مسدودی")]
        public decimal? BlockAmount { get; set; }

        internal async Task Validate(IRequestManager requestManager, PodResultInquiryPodDeposit podDepositResponse)
        {
            if (string.IsNullOrEmpty(PersonCode) || PersonCode.Any(char.IsLetter)
             || (PersonCode.Length != 10 && PersonType == ((int)Shared.PersonType.RealPerson).ToString())
             || (PersonCode.Length != 11 && PersonType == ((int)Shared.PersonType.LegalPerson).ToString())
             || (PersonCode.Length != 13 && PersonType == ((int)Shared.PersonType.ForeignPerson).ToString())
             || (PersonCode.Length != 13 && PersonType == ((int)Shared.PersonType.ForeignLegalPerson).ToString()))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, PodAccountInquiryResultConsts.SourceName, (int)AhkamRsCodeType.InvalidPersonCode);

            if (!(podDepositResponse.DepositType == PersonType.ToSafeInt()))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, PodAccountInquiryResultConsts.SourceName, (int)AhkamRsCodeType.InvalidPersonTypeAccountType);
        }
    }
}
