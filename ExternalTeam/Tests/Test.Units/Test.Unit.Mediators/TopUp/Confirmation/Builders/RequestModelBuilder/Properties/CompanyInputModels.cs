using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.Confirmation.Models;
using Test.Unit.Mediators.TopUp.Confirmation.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Confirmation.Builders.RequestModelBuilder.Properties
{
    internal class CompanyInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var propertyName = nameof(InputRequestTest.Company);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}")
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => null)
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.TheVerificationServiceIsNotAvailableForTheSelectedOrganization.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => RandomGenerator.IntegerMaker.Get(10,20))
                    }),new []{ propertyName}),                   

                    InputTest.Set(new [] { RsCodeResource.RequiredValuesForSelectedOrganizationHaveNotBeenSent.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => 2),
                        DestructionSetting.Set($"{nameof(InputRequestTest.Ebtekar)}",c=>null)
                    }),new []{ nameof(InputRequestTest.Ebtekar)}),
                };

                return theoryData;
            }
        }
    }
}