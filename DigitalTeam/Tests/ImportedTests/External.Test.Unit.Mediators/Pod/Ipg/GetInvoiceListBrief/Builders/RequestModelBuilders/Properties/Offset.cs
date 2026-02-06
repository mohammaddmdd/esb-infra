using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models;

namespace Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief.Builders.RequestModelBuilders.Properties
{
    class Offset : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredFieldsAreNotEnough.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                        DestructionSetting.Set($"{nameof(InputRequest.Offset)}"),
                        DestructionSetting.Set($"{nameof(InputRequest.FirstId)}"),
                        DestructionSetting.Set($"{nameof(InputRequest.LastId)}"),
                    })),


                };

                return theoryData;
            }
        }
    }
}
