using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.InquiryOrder.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.TopUp.InquiryOrder.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.InquiryOrder.Builders.RequestModelBuilder.Properties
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

                    InputTest.Set(new [] { RsCodeResource.InvalidOrganization.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => RandomGenerator.IntegerMaker.Get(20,100))
                    }),new []{ propertyName}),

                    InputTest.Set(new [] { RsCodeResource.NotMatchSendInformationAndSelectedOrganization.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{propertyName}", c => 3),
                         DestructionSetting.Set($"{nameof(InputRequestTest.Ebtekar)}.{nameof(EbtekarDataTest.SaleID)}", c => RandomGenerator.StringMaker.GetNumeric(10)),
                         DestructionSetting.Set($"{nameof(InputRequestTest.Ebtekar)}.{nameof(EbtekarDataTest.Operator)}", c => RandomGenerator.StringMaker.Get(3))
                    }),new []{ propertyName}),
                };

                return theoryData;
            }
        }
    }
}
