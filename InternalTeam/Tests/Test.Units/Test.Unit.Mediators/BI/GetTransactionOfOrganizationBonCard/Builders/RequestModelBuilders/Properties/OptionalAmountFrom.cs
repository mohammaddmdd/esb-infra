using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.BI.GetTransactionOfOrganizationBonCard.Builders.RequestModelBuilder.Properties
{
    public class OptionalAmountFrom : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.AmountFrom);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),new [] { propertyName }),
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName }),
                     InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>null)
                    }),new [] { propertyName })
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.AmountFrom);

                return new TheoryData<InputTest>
                {
                    InputTest.Set(
                        rsCode: new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        requestBody: DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get()) }),
                        extraData: new [] { propertyName })
                 };
            }
        }
    }
}
