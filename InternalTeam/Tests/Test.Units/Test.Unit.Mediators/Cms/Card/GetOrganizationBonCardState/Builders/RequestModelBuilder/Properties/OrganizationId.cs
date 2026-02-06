using System.Collections.Generic;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cms.Card.GetOrganizationBonCardState.Models;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cms.Card.GetOrganizationBonCardState.Builders.RequestModelBuilder
{
    public class OrganizationId : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InFlowInvalidData
        {
            get
            {
                var propertyName = nameof(InputRequestTest.OrganizationId);
                var theoryData = new TheoryData<InputTest>()
                {
                     InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => RandomGenerator.StringMaker.Get())
                    }),new [] { propertyName })
                 };

                return theoryData;
            }
        }
    }
}
