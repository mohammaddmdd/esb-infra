using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Pichak.TransfersChain.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.TransfersChain.Builders.RequestModels
{
    public class RequestModelBuilderSayadId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.SayadId),
                                    Destruction = s => RandomGenerator.StringMaker.Get(18),
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.EmptyField.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.SayadId),
                                    Destruction = s => string.Empty,
                                }
                            })
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.SayadId),
                                }
                            })
                    },
                };

                return theoryData;
            }
        }
    }
}
