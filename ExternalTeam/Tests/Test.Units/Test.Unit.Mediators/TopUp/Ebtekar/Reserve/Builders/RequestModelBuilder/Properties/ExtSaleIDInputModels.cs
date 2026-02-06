using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Models;

namespace Test.Unit.Mediators.TopUp.Ebtekar.Reserve.Builders.RequestModelBuilder.Properties
{
    public class ExtSaleIDInput : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ExtSaleID)}")
                    }),new []{ nameof(InputRequestTest.ExtSaleID) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ExtSaleID)}", c => null)
                    }),new []{ nameof(InputRequestTest.ExtSaleID) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.ExtSaleID)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.ExtSaleID) }),                    
                };

                return theoryData;
            }
        }
    }
}
