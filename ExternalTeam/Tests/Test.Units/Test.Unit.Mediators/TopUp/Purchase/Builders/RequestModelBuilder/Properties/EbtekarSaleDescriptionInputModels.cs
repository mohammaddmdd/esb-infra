using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Purchase.Models;
using Test.Unit.Mediators.TopUp.Purchase.Models.SubModels;

namespace Test.Unit.Mediators.TopUp.Purchase.Builders.RequestModelBuilder.Properties
{
    internal class EbtekarSaleDescriptionInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidModels
        {
            get
            {
                var propertyName = $"{nameof(InputRequestTest.Ebtekar)}.{nameof(EbtekarDataInputTest.SaleDescription)}";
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
