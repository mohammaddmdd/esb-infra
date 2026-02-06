using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Shared;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Models.Pod;
using Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.RequestModelBuilder;

namespace Test.Unit.Mediators.Digital.Pod.AccountInquiry.Siagh.AccountInquiryResult.Builders.Properties.Pod
{
    internal class HasPerson : PodResponseModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var propName = $"{nameof(InquiryPodDepositResponseTest.ResultData)}.{nameof(PodResultDataTest.Result)}.{nameof(PodResultInquiryPodDepositTest.Owners)}[0].PersonType";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new[] { (int)AhkamRsCode.DepositOwnerDoeNotMatchWithDepositNumber },
                    DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propName,c=>((int)PersonTypes.RealPerson).ToString()),
                         DestructionSetting.Set($"{nameof(InquiryPodDepositResponseTest.ResultData)}.{nameof(PodResultDataTest.Result)}.{nameof(PodInputRequest.PersonCode)}",c=>RandomGenerator.StringMaker.GetNumeric(10))
                    })
                    ),
                };
                return theoryData;
            }
        }

    }
}
