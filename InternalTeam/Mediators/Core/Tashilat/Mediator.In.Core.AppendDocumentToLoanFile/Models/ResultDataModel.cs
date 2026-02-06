namespace Mediator.In.Core.AppendDocumentToLoanFile.Models
{
    public class ResultDataModel
    {
        public string Status { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                Status = responseModel.Status
            };
        }
    }
}
