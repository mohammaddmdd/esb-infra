using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Models;

namespace Test.Unit.Mediators.ModernBanking.GetCardDepositBookRecords.Builders.RequestModelBuilder.Properties
{
    public class Subsystem : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTestModel.SubSystem);
                var extraData = new[] { propertyName };

                return new TheoryData<InputTest>
                {
                    new InputTest
                    {
                        RsCode = new[] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                        RequestBody = DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting> { DestructionSetting.Set(propertyName) }),
                        ExtraData = extraData
                    }
                 };
            }
        }
    }
}