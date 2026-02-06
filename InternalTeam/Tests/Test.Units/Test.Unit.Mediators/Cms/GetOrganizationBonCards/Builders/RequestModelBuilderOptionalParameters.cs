using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cms.GetOrganizationBonCards.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cms.GetOrganizationBonCards.Builders
{
    public class RequestModelBuilderOptionalParameters : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var result = new TheoryData<InputTest>() {

                    new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.CustomerNumber),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.CustomerNumber) }
                                    },
                    new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.CardNumber),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.CardNumber) }
                                    },
                    new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.CardState),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.CardState) }
                                    },
                    new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.FirstResult),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.FirstResult) }
                                    },
                     new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.OrganizationId),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.OrganizationId) }
                                    },
                        new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.MaxResult),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.MaxResult) }
                                    },
                    new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.IssueDateFrom),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.IssueDateFrom) }
                                    },
                     new InputTest()
                                    {
                                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                                            {
                                                new DestructionSetting()
                                                {
                                                    PropertyName = nameof(InputRequestModelTest.IssueDateTo),
                                                }
                                            }),
                                        ExtraData = new[] { nameof(InputRequestModelTest.IssueDateTo) }
                                    },

                };

                return result;



            }


        }
    }
}
