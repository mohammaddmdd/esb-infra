using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Models;

namespace Test.Unit.Mediators.ModernBanking.PayInstallmentMergedSepah.Builders.RequestModelBuilder.Properties
{
    public class SourceDepositNumber : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.SourceDepositNumber);
                var theoryData = new TheoryData<InputTest>()
                {
                                           InputTest.Set(new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c =>string.Empty)
                    }),new [] { propertyName }),
                 };

                return theoryData;
            }
        }
    }
}
