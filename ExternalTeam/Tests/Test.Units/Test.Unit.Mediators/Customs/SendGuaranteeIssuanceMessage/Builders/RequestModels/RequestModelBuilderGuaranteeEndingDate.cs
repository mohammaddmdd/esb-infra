using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Customs.SendGuaranteeIssuanceMessage.Builders.RequestModels
{
    public class RequestModelBuilderGuaranteeEndingDate : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequest.GuaranteeEndingDate),
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.GuaranteeEndingDate) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.GuaranteeEndingDate),
                                    Destruction=d=>string.Empty
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.GuaranteeEndingDate) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidDateFormat.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.GuaranteeEndingDate),
                                    Destruction=d=>RandomGenerator.StringMaker.GetPerisanDateTime(string.Empty)
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.GuaranteeEndingDate) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidDateFormat.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.GuaranteeEndingDate),
                                    Destruction=d=>RandomGenerator.StringMaker.Get()
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.GuaranteeEndingDate) }
                    }
                };

                return theoryData;
            }
        }
    }
}
