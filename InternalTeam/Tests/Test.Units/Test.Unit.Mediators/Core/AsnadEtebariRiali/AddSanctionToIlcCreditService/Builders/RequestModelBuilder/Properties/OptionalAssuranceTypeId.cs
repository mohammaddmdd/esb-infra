using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Models;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Builders.RequestModelBuilder.Properties
{
    public class OptionalAssuranceTypeId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowValidData
        {
            get
            {
                var propertyName = nameof(InputRequestModelTest.AssuranceTypeId);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),new [] { propertyName })
                };

                return theoryData;
            }
        }
    }
}
