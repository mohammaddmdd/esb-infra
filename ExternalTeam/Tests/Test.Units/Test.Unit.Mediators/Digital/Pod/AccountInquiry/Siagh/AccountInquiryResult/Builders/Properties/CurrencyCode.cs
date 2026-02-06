using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Shared;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models.Pod;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.Properties
{
    internal class CurrencyCode : PodResponseModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propName = $"{nameof(InquiryPodDepositResponseTest.ResultData)}.{nameof(PodResultDataTest.Result)}.{nameof(PodResultInquiryPodDepositTest.CurrencyCode)}";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[] { (int)AhkamRsCode.CurrencyAccount },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propName,c=>RandomGenerator.StringMaker.Get()),
                         DestructionSetting.Set($"{nameof(InquiryPodDepositResponseTest.ResultData)}.{nameof(PodResultDataTest.Result)}.{nameof(PodInputRequest.PersonCode)}",c=>RandomGenerator.StringMaker.GetNumeric(10))
                    })
                    ),
                };
                return theoryData;
            }
        }

    }

}

