using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Builders.RequestModelBuilder;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Builders.RequestModelBuilder.Properties
{
    public class PanInputModels : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequestTest.Pan),
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequestTest.Pan) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Pan),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Pan) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Pan),
                                    Destruction=d=>null
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Pan) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Pan),
                                    Destruction=d=>RandomGenerator.StringMaker.GetNumeric(15)
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Pan) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Pan),
                                    Destruction=d=>RandomGenerator.StringMaker.GetNumeric(18)
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Pan) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Pan),
                                    Destruction=d=>RandomGenerator.StringMaker.GetNumeric(20)
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Pan) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Pan),
                                    Destruction=d=>RandomGenerator.StringMaker.Get(16)
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Pan) }
                    }
                };

                return theoryData;
            }
        }
    }
}
