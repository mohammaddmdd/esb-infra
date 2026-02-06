using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Sayah.ChangeAccount.Models;

namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.RequestModels
{
    internal class RequestModelBuilderArzCode : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequest.ArzCode),
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequest.ArzCode) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.ArzCode),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequest.ArzCode) }
                    }
                };

                return theoryData;
            }
        }
    }
}
