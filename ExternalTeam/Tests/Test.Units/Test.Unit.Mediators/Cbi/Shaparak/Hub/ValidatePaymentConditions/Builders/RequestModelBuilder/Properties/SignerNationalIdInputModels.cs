using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.ValidatePaymentConditions.Builders.RequestModelBuilder.Properties
{
    public class SignerNationalIdInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var propertyName = "Signers[0].SignerNationalId";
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
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = propertyName,
                                    Destruction = s => string.Empty,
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
