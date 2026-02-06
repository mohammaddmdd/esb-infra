using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief.Builders.RequestModelBuilders.Properties
{
    class FromDate : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidDateFormat.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.FromDate)}",c=>RandomGenerator.StringMaker.GetNumeric(8))
                    })),
                };

                return theoryData;
            }
        }
    }
}
