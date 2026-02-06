using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Pod.EventsFire.Models;

namespace Test.Unit.Mediators.Pod.EventsFire.Builders.RequestModelBuilder.Properties
{
    public class PrimaryIdType:BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.EmptyField.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "RecipientInfos[0].PrimaryIdType",
                                    Destruction = s => string.Empty,
                                }
                            }),
                        ExtraData=new[]{ "RecipientInfos[0].PrimaryIdType" }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "RecipientInfos[0].PrimaryIdType",
                                    Destruction = s => null,
                                }
                            }),
                         ExtraData=new[]{ "RecipientInfos[0].PrimaryIdType" }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "RecipientInfos[0].PrimaryIdType"
                                }
                            })
                    }
                };

                return theoryData;
            }
        }
    }
}
