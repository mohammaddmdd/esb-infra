using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Models;

namespace Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Builders.RequestModels
{
    public class RequestModelBuilderAmount : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Amount),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.Amount) }
                    }
                };

                return theoryData;
            }
        }
    }
}
