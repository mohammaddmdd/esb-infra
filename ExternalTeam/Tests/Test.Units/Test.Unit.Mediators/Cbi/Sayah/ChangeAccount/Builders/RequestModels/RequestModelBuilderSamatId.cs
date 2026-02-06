using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Sayah.ChangeAccount.Models;

namespace Test.Unit.Mediators.Cbi.Sayah.ChangeAccount.Builders.RequestModels
{
    internal class RequestModelBuilderSamatId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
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
                                    PropertyName = nameof(InputRequest.SamatId),
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequest.SamatId) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.SamatId),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequest.SamatId) }
                    }
                };

                return theoryData;
            }
        }
    }
}
