using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.CheckRealCustomerAgeService.Models
{
    public class ResultDataModel
    {
        public string CustomerNumber { get; set; }
        public bool IsUnder18YearsOld { get; set; }
        public bool IsGrowthOrder { get; set; }
        public bool IsInIncapableList { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
                return null;

            return new ResultDataModel 
            { 
                CustomerNumber = responseModel.CustomerNumber,
                IsGrowthOrder = responseModel.IsGrowthOrder.ToSafeBool(),
                IsInIncapableList = responseModel.IsInIncapableList.ToSafeBool(),
                IsUnder18YearsOld = responseModel.IsUnder18YearsOld.ToSafeBool()
            };
        }
    }
}


