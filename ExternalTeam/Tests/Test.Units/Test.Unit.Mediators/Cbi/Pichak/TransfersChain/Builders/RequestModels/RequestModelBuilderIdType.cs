using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Pichak.TransfersChain.Models;
using Test.Unit.Shared.Generators;


namespace Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.RequestModels
{
    public class RequestModelBuilderIdType: BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {                   
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.IdType),
                                }
                            })
                    }
                };

                return theoryData;
            }
        }
    }
}
