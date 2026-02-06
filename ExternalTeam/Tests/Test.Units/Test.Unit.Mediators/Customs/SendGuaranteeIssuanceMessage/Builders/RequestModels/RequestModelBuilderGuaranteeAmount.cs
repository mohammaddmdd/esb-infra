using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Customs.SendGuaranteeIssuanceMessage.Builders.RequestModels
{
    public class RequestModelBuilderGuaranteeAmount : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequest.GuaranteeAmount),
                                    Destruction=d=>RandomGenerator.StringMaker.Get()
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.GuaranteeAmount) }
                    }
                };

                return theoryData;
            }
        }
    }
}
