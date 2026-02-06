using MediatorModels = Mediator.Pichak.DynamicInfoInquiry;
using Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Models;

namespace Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Builders.RequestModelBuilder
{
    public class OutputRequestModelBuilder
    {
        public static OutputRequest Create(MediatorModels.RequestModel requestModel)
        {
            return new OutputRequest()
            {
                SayadId = requestModel.SayadId,
                Amount = requestModel.Amount,
                DueDate = requestModel.DueDate,
                IdCode = requestModel.IdCode,
                IdType = requestModel.IdType,
            };
        }
    }
}
