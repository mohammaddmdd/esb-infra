using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Notinou.NotificationUpdateProfile.Builders.RequestModelBuilder.Properties
{
    public class ConditionId : BaseRequestModelBuilder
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
                                    PropertyName = "Conditions[0].ConditionId",
                                    Destruction = s => string.Empty,
                                }
                            }),
                        ExtraData=new[]{ "Conditions[0].ConditionId" }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Conditions[0].ConditionId",
                                    Destruction = s => null,
                                }
                            }),
                         ExtraData=new[]{ "Conditions[0].ConditionId" }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = "Conditions[0].ConditionId"
                                }
                            })
                    }
                };

                return theoryData;
            }
        }
    }
}
