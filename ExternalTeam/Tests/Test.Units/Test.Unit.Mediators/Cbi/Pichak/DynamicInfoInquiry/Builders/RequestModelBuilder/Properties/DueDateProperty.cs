using System.Collections.Generic;
using Test.Unit.Shared.Models;
using Xunit;
using Mediator.Pichak.DynamicInfoInquiry;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Helpers;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.DynamicInfoInquiry.Builders.RequestModelBuilder.Properties
{
    internal class DueDateProperty : RequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheory
        {
            get
            {
                var propertyPath = nameof(RequestModel.DueDate);
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath)
                    }),new[] { propertyPath }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>null)
                    }),new[] { propertyPath }),
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>string.Empty)
                    }),new[] { propertyPath }),
                
                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>RandomGenerator.StringMaker.GetPerisanDateTime("yyyy/MM/dd/HH:mm:ss"))
                    }),new[] { propertyPath })
                };

                return theoryData;
            }
        }
    }
}
