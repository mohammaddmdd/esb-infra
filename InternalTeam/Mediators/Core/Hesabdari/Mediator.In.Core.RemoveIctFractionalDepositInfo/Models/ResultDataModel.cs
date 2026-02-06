namespace Mediator.In.Core.RemoveIctFractionalDepositInfo.Models
{
    public class ResultDataModel
    {
        public string SourceDepositNumber { get; set; }
        public string LastOperationCode { get; set; }
        public string ApplyDate { get; set; }
        public string RemoveDate { get; set; }
        public string BillNumberFormat { get; set; }
        public string DocumentItemCommentFormat { get; set; }
        public string PspCode { get; set; }

        public static ResultDataModel Set(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }
            return new ResultDataModel
            {
                SourceDepositNumber = responseModel.SrcDepositNumber,
                LastOperationCode = responseModel.LastOperationCode,
                ApplyDate = responseModel.ApplyDate,
                RemoveDate = responseModel.RemoveDate,
                BillNumberFormat = responseModel.BillNumberFormat,
                DocumentItemCommentFormat = responseModel.DocItemCommentFormat,               
                PspCode = responseModel.PspCode               
            };
        }
    }
}