using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Core.Moshtarian.SearchCustomerImageInquiryInfoByCustomerNumber.Models;

namespace Test.Unit.Mediators.Core.Moshtarian.SearchCustomerImageInquiryInfoByCustomerNumber.Builders.RequestModelBuilder.Properties
{
    public class CustomerNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.CustomerNumber);
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>RandomGenerator.StringMaker.Get())
                    }),new [] { propertyName }),
                      InputTest.Set(new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName }),
                      InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    }),new [] { propertyName }),
                 };

                return theoryData;
            }
        }
    }
}
