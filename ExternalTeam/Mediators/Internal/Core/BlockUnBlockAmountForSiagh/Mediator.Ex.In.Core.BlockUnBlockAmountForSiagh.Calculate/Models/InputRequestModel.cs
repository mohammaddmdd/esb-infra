using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Models.SubModels;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Helpers;
using Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Shared;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.In.Core.BlockUnBlockAmountForSiagh.Calculate.Models
{
    public class InputRequest
    {
        [Description("کد مرجع درخواست کننده")]
        public string Organization { get; set; }

        [Description("شماره نامه ابطال مسدودی")]
        public string LetterNumber { get; set; }

        [Description("شماره حساب بصورت شبا")]
        public string AccountNumber { get; set; }

        [Description("شماره نامه مسدودی")]
        public string BlockLetterNumber { get; set; }

        [Description("نوع فرد")]
        public PersonTypes PersonType { get; set; }

        [Description("شناسه فرد")]
        public string PersonCode { get; set; }

        [Description("نوع درخواست")]
        public bool? IsReal { get; set; }

        [Description("مبلغ مسدودی")]
        public decimal? BlockAmount { get; set; }

        [Description("تاریخ سررسید")]
        public string DueDate { get; set; }

        [Description("توضیحات")]
        public string Description { get; set; }

        public async Task Validate(IRequestManager requestManager, AccountOwnershipType accountOwnershipType)
        {
            if (!(accountOwnershipType.Code.GetValueOrDefault() == (int)PersonType))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.InvalidPersonTypeAccountType);

            if (string.IsNullOrEmpty(PersonCode) || PersonCode.Any(char.IsLetter)
             || (PersonCode.Length != 10 && PersonType == PersonTypes.RealPerson)
             || (PersonCode.Length != 11 && PersonType == PersonTypes.LegalPerson)
             || (PersonCode.Length != 13 && PersonType == PersonTypes.ForeignPerson)
             || (PersonCode.Length != 13 && PersonType == PersonTypes.ForeignLegalPerson))
                await ExceptionHelper.GenerateExceptionWithMessage(requestManager, "Ahkam", (int)AhkamRsCodeType.InvalidPersonCode);
        }
    }

    public class GetAccountInfoLightInputRequest
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public GetAccountInfoLightResultData ResultData { get; set; }
    }
}
