
using Xunit;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Builders.RequestModelBuilder
{
    public class CustomerNumberNationalCodeInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModelCustomerNumber, new List<DestructionSetting>
                        {
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.CustomerNumbers)
                            },
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.NationalCodes)
                            }
                        }),
                        ExtraData = new[] { nameof(InputRequestTest.CustomerNumbers), nameof(InputRequestTest.NationalCodes) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModelCustomerNumber, new List<DestructionSetting>
                        {
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.CustomerNumbers),
                                Destruction = x=>null
                            },
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.NationalCodes),
                                Destruction = x=>null
                            }
                        }),
                        ExtraData = new[] { nameof(InputRequestTest.CustomerNumbers), nameof(InputRequestTest.NationalCodes) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.JustOneItemMustFill.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModelCustomerNumber, new List<DestructionSetting>
                        {
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.CustomerNumbers),
                                Destruction = x=>new List<string>{ RandomGenerator.StringMaker.GetNumeric(7) }
                            },
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.NationalCodes),
                                Destruction = x=>new List<string>{ RandomGenerator.StringMaker.GetNumeric(7) }
                            }
                        }),
                        ExtraData = new[] { nameof(InputRequestTest.CustomerNumbers), nameof(InputRequestTest.NationalCodes) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.AtLeastOneOfTheParametersIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModelCustomerNumber, new List<DestructionSetting>
                        {
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.CustomerNumbers),
                                Destruction = x=>new List<string>{  }
                            },
                            new DestructionSetting()
                            {
                                PropertyName = nameof(InputRequestTest.NationalCodes),
                                Destruction = x=>new List<string>{ }
                            }
                        }),
                        ExtraData = new[] { nameof(InputRequestTest.CustomerNumbers), nameof(InputRequestTest.NationalCodes) }
                    }
                };
                return theoryData;
            }
        }
    }
}
