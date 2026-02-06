using Mediator.Ex.In.Cms.GetCardInformation.Calculate.Models.SubModels;

namespace Mediator.Ex.In.Cms.GetCardInformation.Calculate.Models
{
    public class InputRequest
    {
        public string MobileNumber { get; set; }
    }
    public class CardInformationInputRequest: Result
    {
        public CardInformationResultData ResultData { get; set; }
    }
}
