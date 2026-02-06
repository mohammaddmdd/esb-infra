using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Builders.RequestModel.Properties
{
    internal class PanInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTest.Pan);
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                }
                            }),
                        ExtraData = new[] { propertyName }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction= s => string.Empty
                                }
                            }),
                         ExtraData = new[] { propertyName }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction= s => null
                                }
                            }),
                         ExtraData = new[] { propertyName }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidValue.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = x => RandomGenerator.StringMaker.Get()
                                }
                            }),
                         ExtraData=new[] { propertyName }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction= x =>RandomGenerator.StringMaker.GetNumeric(15)
                                }
                            }),
                         ExtraData = new[] { propertyName }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction= x =>RandomGenerator.StringMaker.GetNumeric(17)
                                }
                            }),
                         ExtraData = new[] { propertyName }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction= x =>RandomGenerator.StringMaker.GetNumeric(18)
                                }
                            }),
                         ExtraData = new[] { propertyName }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidCardLength.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction= x => RandomGenerator.StringMaker.GetNumeric(20)
                                }
                            }),
                         ExtraData = new[] { propertyName }
                    },
                };

                return theoryData;
            }
        }
    }
}