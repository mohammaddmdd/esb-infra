
namespace Mediator.In.Cms.GetOrganizationBonCardState.Models
{
    public class ResultDataModel
    {
        public string CardNumber { get; set; }
        public string CardHolderFullName { get; set; }
        public string CardHolderPersonnelNo { get; set; }
        public string IssueDate { get; set; }
        public string CardState { get; set; }
        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel
            {
                CardNumber = responseModel.CardPAN,
                CardHolderFullName = responseModel.CardHolderFullName,
                CardHolderPersonnelNo = responseModel.CardHolderPersonnelNo,
                IssueDate = responseModel.IssueDate,
                CardState = responseModel.CardState 
            };
        }
    }
}
