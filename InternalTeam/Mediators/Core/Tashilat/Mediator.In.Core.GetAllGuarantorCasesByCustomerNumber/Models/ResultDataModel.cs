using Newtonsoft.Json;

namespace Mediator.In.Core.GetAllGuarantorCasesByCustomerNumber.Models

{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<LoanFileStatusInformation> Result { get; set; }
        public string TotalCount { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null
                || responseModel.LoanFileInformations == null
                || responseModel.LoanFileInformations.LoanFileStatusInformation == null
                || !responseModel.LoanFileInformations.LoanFileStatusInformation.Any())
                return null;

            return new ResultDataModel
            {
                TotalCount = responseModel.TotalCount,
                Result = responseModel.LoanFileInformations.LoanFileStatusInformation?
              .Select(item => new LoanFileStatusInformation
              {
                  FileNumber = item.FileNumber,
                  Status = item.Status,
                  Title = item.Title,
                  GrantDate = item.GrantDate,
                  ApprovedAmount = item.ApprovedAmount,
              }).ToList()
            };
        }
    }
}
