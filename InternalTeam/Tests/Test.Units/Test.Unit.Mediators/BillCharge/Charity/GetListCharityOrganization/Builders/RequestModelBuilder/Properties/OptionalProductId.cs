using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Models;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Builders.RequestModelBuilder.Properties
{
    public class OptionalProductId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.ProductId),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.ProductId) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.ProductId),
                                    Destruction = d => string.Empty
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.ProductId) }
                    },

                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.ProductId),
                                    Destruction = d => null
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.ProductId) }
                    },
                };

                return theoryData;
            }
        }
    }
}