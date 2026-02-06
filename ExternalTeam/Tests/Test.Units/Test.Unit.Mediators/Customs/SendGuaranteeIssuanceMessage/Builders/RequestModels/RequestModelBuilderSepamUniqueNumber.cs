using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Customs.SendGuaranteeIssuanceMessage.Builders.RequestModels
{
    public class RequestModelBuilderSepamUniqueNumber : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequest.SepamUniqueNumber),
                                }
                            }),
                        ExtraData=new[] { nameof(InputRequest.SepamUniqueNumber) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.SepamUniqueNumber),
                                    Destruction=d=>string.Empty
                                }
                            }),
                         ExtraData=new[] { nameof(InputRequest.SepamUniqueNumber) }
                    }
                };

                return theoryData;
            }
        }
    }
}
