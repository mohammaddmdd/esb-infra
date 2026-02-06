using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Sepordeh.CloseCurrentSavingDeposits.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Sepordeh.CloseCurrentSavingDeposits.Builders.RequestModelBuilder.Properties
{
    public class DepositNumbers : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.DepositNumbers);
                var theoryData = new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    }),
                    new [] { propertyName }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                         DestructionSetting.Set(propertyName, c => string.Empty)
                    }),
                    new [] { propertyName }),

                    InputTest.Set(new [] { RsCodeResource.NoValueHasBeenSentForTheMandatoryInputParameter.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>
                    {
                         DestructionSetting.Set(propertyName, c => new List<string>{ string.Empty })
                    }),
                    new [] { $"{propertyName}[0]" })
                 };

                return theoryData;
            }
        }
    }
}

