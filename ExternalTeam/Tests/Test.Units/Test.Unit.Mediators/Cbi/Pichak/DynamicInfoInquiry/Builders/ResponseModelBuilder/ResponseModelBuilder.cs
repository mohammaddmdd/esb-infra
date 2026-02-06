using System.Collections.Generic;
using Mediator.Pichak.DynamicInfoInquiry;
using Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Helpers;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public static PichakSuccessResponse BuildSuccessResponse()
        {
            return new PichakSuccessResponse
            {
                Holders = new List<Holder>
                {
                    new Holder()
                    {
                        Name = RandomGenerator.StringMaker.Get(),
                        IdCode = RandomGenerator.StringMaker.Get(),
                        IdType = RandomGenerator.IntegerMaker.Get(),
                    }
                }
            };
        }
        public static PichakFailedResponseModel BuildFailedResponse()
        {
            return new PichakFailedResponseModel()
            {
                ErrorCode = "CC100",
                ErrorMessage = "There is no check with this sayadID in the system"
            };
        }
        public static PichakFailedValidationResponseModel BuildFailedValidationResponse()
        {
            return new PichakFailedValidationResponseModel()
            {
                ErrorCode = "SYS101",
                ErrorMessage = new Dictionary<string, string>{
                                                        { PropertyPathHelper.GetFullPath<RequestModel>(x=>x.SayadId), "must not be empty" },
                                                        { PropertyPathHelper.GetFullPath<RequestModel>(x=>x.Amount), "must not be empty" },
                                                        { PropertyPathHelper.GetFullPath<RequestModel>(x=>x.DueDate), "must not be empty" },
                                                        { PropertyPathHelper.GetFullPath<RequestModel>(x=>x.IdCode) , "must not be empty" },
                                                        { PropertyPathHelper.GetFullPath<RequestModel>(x=>x.IdType) , "must not be empty" },
                                                  }
            };
        }
    }
}
