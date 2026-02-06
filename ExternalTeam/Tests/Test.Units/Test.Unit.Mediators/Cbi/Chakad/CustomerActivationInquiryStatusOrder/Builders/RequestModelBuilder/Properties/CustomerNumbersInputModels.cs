using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusOrder.Builders.RequestModelBuilder.Properties
{
    internal class CustomerNumbersInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidData
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[]{ RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModelCustomerNumber,new List<DestructionSetting>
                    {
                        DestructionSetting.Set($"{nameof(InputRequestTest.CustomerNumbers)}",c=>new List<string>{RandomGenerator.StringMaker.Get() })
                    }), new[] { nameof(InputRequestTest.CustomerNumbers) }),
                };

                return theoryData;
            }
        }
    }
}
