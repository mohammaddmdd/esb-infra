using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Ipg.GetCardInformation.Models;

namespace Test.Unit.Mediators.Ipg.GetCardInformation.Builders.RequestModelBuilder.Properties
{
    public class MerchantCodeInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.MerchantCode)}")
                    }),new []{ nameof(InputRequestTest.MerchantCode) }),                                      
                };

                return theoryData;
            }
        }
    }
}