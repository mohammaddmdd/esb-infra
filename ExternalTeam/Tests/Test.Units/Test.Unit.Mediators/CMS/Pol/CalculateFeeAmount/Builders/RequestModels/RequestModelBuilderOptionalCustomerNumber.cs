using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Models;

namespace Test.Unit.Mediators.CMS.Pol.CalculateFeeAmount.Builders.RequestModels
{
    public class RequestModelBuilderOptionalCustomerNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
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
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.CustomerNumber),
                                    Destruction = d => string.Empty
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.CustomerNumber) }
                    },

                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.CustomerNumber),
                                    Destruction = d => null
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.CustomerNumber) }
                    },
                };

                return theoryData;
            }
        }
    }
}
