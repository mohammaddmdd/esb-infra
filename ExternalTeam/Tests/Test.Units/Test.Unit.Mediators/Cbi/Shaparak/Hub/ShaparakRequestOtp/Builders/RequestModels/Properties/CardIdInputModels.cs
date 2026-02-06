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
    internal class CardIdInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.CardId)}";
                var theoryData = new TheoryData<InputTest>()
                {
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(15),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => string.Empty,
                                }
                            }),
                        ExtraData=new[]{ propertyName }
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(18),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => string.Empty,
                                }
                            }),
                        ExtraData=new[]{ propertyName }
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(20),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => string.Empty,
                                }
                            }),
                        ExtraData=new[]{ propertyName }
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.CardNumberNotEntered.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => string.Empty,
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => string.Empty,
                                }
                            }),

                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.CardNumberNotEntered.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => null,
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s =>null,
                                }
                            }),

                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.CardNumberNotEntered.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}"
                                }
                            }),

                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.JustOneItemMustFill.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(16),
                                },
                                new DestructionSetting()
                                {
                                    PropertyName =  $"{nameof(InputRequestTest.SourcePAN)}",
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(16),
                                }
                            }),
                    },
                };
                return theoryData;
            }
        }
    }
}
