using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Confirmation.Models;
using Test.Unit.Mediators.TopUp.Confirmation.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Confirmation.Builders.RequestModelBuilder.Properties
{
    internal class EbtekarSaleIDInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModels
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.Ebtekar)}.{nameof(EbtekarDataInputTest.SaleID)}";
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName)
                    }),new []{ propertyName }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => null)
                    }),new []{ propertyName }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(EbtekarValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyName, c => string.Empty)
                    }),new []{ propertyName }),

                };

                return theoryData;
            }
        }
    }
}