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
    public class TraceInputModels : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequestTest.Trace),
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequestTest.Trace) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Trace),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Trace) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Trace),
                                    Destruction=d=>null
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Trace) }
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Trace),
                                    Destruction=d=>RandomGenerator.StringMaker.GetNumeric(9)
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Trace) }
                    },
                        new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Trace),
                                    Destruction=d=>RandomGenerator.StringMaker.Get(7)
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequestTest.Trace) }
                    }
                };

                return theoryData;
            }
        }
    }
}
