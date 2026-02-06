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
    public class TransactionTypeInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.TransactionType)}";
                var theoryData = new TheoryData<InputTest>()
                {
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => null,
                                }
                            }),
                        ExtraData=new[]{ propertyName }
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName
                                }
                            }),
                        ExtraData=new[]{ propertyName }
                    },
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => RandomGenerator.StringMaker.GetNumeric(2).ToSafeInt(),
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
                      new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidTransactionType.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => RandomGenerator.IntegerMaker.Get(6,9),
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
    }
}
