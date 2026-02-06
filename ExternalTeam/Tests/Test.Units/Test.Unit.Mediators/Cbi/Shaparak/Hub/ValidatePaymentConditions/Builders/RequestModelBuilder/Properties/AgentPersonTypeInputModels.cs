using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Builders.RequestModelBuilder.Properties
{
    public class AgentPersonTypeInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidData
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.AgentPersonType)}";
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
                        ExtraData = new[] { propertyName }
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
                        ExtraData = new[] { propertyName }
                    },                   
                };
                return theoryData;
            }
        }

        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.AgentPersonType)}";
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
                                    Destruction = s => RandomGenerator.IntegerMaker.Get(10,100),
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
