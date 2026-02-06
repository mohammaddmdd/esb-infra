using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ShaparakRequestOtp.Builders.RequestModels.Properties
{
    public class SeqNumberInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.SeqNumber)}";
                var theoryData = new TheoryData<InputTest>()
                {
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(7),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(InputRequestTest.CardId)}",
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(16),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => string.Empty,
                                }
                            }),
                        ExtraData=new[]{ propertyName }
                    },
                };
                return theoryData;
            }
        }
        public static TheoryData<InputTest> ValidData
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.SeqNumber)}";
                var theoryData = new TheoryData<InputTest>()
                {
                      new InputTest()
                    {
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(InputRequestTest.CardId)}",
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(16),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => string.Empty,
                                }
                            })
                    },
                      new InputTest()
                    {
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => null,
                                },
                                new DestructionSetting()
                                {
                                    PropertyName = $"{nameof(InputRequestTest.CardId)}",
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(16),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => string.Empty,
                                }
                            })
                    },
                };
                return theoryData;
            }
        }
    }
}
