using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Models;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Builders.RequestModelBuilder.Properties
{
    public class SanctionDuration : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.SanctionDuration);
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
