using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.Moshtarian.CheckIsInGreylistByCustomerNumber.Models;
 

namespace Test.Unit.Mediators.Core.Moshtarian.CheckIsInGreylistByCustomerNumber.Builders.RequestModelBuilder
{
    public class RequestModelBuilderCustomerNumber : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequestTest.CustomerNumber),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.CustomerNumber) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.CustomerNumber),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.CustomerNumber) }
                    }
                };

                return theoryData;
            }
        }
    }
}
