using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Models;

namespace Test.Unit.Mediators.BillCharge.Charity.GetListCharityOrganization.Builders.RequestModelBuilder.Properties
{
    public class OptionalSender : BaseRequestModelBuilder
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
                                    PropertyName = nameof(InputRequestTest.Sender),
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.Sender) }
                    },
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Sender),
                                    Destruction = d => string.Empty
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.Sender) }
                    },

                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.SuccessResult.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequestTest.Sender),
                                    Destruction = d => null
                                }
                            }),
                        ExtraData = new[] { nameof(InputRequestTest.Sender) }
                    },
                };

                return theoryData;
            }
        }
        }
}