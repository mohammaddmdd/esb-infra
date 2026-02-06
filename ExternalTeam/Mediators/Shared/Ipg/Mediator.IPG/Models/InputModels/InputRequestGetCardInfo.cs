using Mediator.IPG.Helper;
using Mediator.IPG.Shareds;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.IPG.Models.InputModels
{
    public class InputRequestGetCardInfo : InputRequestBody
    {
        public async Task Validate(UtilityManagments utilityManagments, string bankName, List<string> ignoreCheckCardValuesByBankName = null)
        {
            if (DestinationCardNumber == SourceCardNumber)
            {
                var errorList = new List<ErrorItem>
                {
                    CommonHelpers.GetErrorItem((int)RsCodeType.SameSourceAndDestCardNumber, nameof(DestinationCardNumber), DestinationCardNumber),
                    CommonHelpers.GetErrorItem((int)RsCodeType.SameSourceAndDestCardNumber, nameof(SourceCardNumber), SourceCardNumber)
                };
                throw new MediatorException("SourceAndDestinationCardEquals", (int)RsCodeType.WrongInputParameters, errorList);
            }
            if (ignoreCheckCardValuesByBankName == null || !ignoreCheckCardValuesByBankName.Any(a => a.Equals(bankName, System.StringComparison.OrdinalIgnoreCase)))
            {
                if (!await utilityManagments.CheckCardNumber(SourceCardNumber))
                    throw new MediatorException("SourceCardInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(SourceCardNumber), SourceCardNumber));

                if (!await utilityManagments.CheckCardNumber(DestinationCardNumber))
                    throw new MediatorException("DestinationCardInvalid", (int)RsCodeType.WrongInputParameters, CommonHelpers.GetErrorList((int)RsCodeType.NotApproval, nameof(DestinationCardNumber), DestinationCardNumber));
            }
        }
    }
}
