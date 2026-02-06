using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Sayah.ChangeAccount.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.RequestModels
{
    internal class RequestModelBuilderChangeDate : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequest.ChangeDate),
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequest.ChangeDate) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.ChangeDate),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequest.ChangeDate) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidDateFormat.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.ChangeDate),
                                    Destruction=d=>RandomGenerator.StringMaker.GetPerisanDateTime(string.Empty)
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.ChangeDate) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidDateFormat.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.ChangeDate),
                                    Destruction=d=>RandomGenerator.StringMaker.Get()
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.ChangeDate) }
                    }
                };

                return theoryData;
            }
        }
    }
}
