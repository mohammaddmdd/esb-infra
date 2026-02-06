using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetCustomerInfoByDeposit.Models
{
    public class ResultDataModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<DepositsCustomersInfo> Result { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null 
                || responseModel?.DepositsCustomersInfos == null 
                || responseModel?.DepositsCustomersInfos?.DepositsCustomersInfo == null 
                || !responseModel.DepositsCustomersInfos.DepositsCustomersInfo.AnyNotNull())
                return null;

            return new ResultDataModel
            {
                Result = responseModel?.DepositsCustomersInfos?.DepositsCustomersInfo?
              .Select(item => new DepositsCustomersInfo
              {
                  NationalId = item.NationalId,
                  CustomerNumber = item.CustomerNumber,
                  CustomerRelationValue =   item.CustomerRelationValue,
                  CustomerRelationCode = item.CustomerRelationCode,
                  RelationValidationStartDate = item.RelationValidationStartDate,
                  RelationValidationEndDate = item.RelationValidationEndDate,
              }).ToList()
            };
        }
    }
}

