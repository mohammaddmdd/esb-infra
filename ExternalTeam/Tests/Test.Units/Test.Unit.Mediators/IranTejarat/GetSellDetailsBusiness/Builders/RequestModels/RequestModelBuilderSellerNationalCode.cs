using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models;

namespace Test.Unit.Mediators.IranTejarat.GetSellDetailsBusiness.Builders.RequestModels
{
    public class RequestModelBuilderSellerNationalCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.SellerNationalCode),
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.SellerNationalCode) }
                    },
                     new InputTest()
                    {
                        RsCode = new[] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt()  },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>
                            {
                                new DestructionSetting()
                                {
                                    PropertyName = nameof(InputRequest.SellerNationalCode),
                                    Destruction=d=>string.Empty
                                }
                            }),
                           ExtraData=new[] { nameof(InputRequest.SellerNationalCode) }
                    }
                };

                return theoryData;
            }
        }
    }
}
