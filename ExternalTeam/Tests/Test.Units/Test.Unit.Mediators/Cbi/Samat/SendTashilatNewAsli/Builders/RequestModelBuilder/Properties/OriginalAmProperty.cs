using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.RequestModelBuilder.Properties
{

    public class OriginalAmProperty : RequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidTheories
        {
            get
            {
                string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.OriginalAm);
                var theoryList = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(PropertyPath)
                    }),new[] { PropertyPath }),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(PropertyPath,c=>null)
                    }),new[] { PropertyPath }),
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(PropertyPath,c=>string.Empty)
                    }),new[] { PropertyPath }),
                    InputTest.Set(new [] { RsCodeResource.InvalidInputAmount.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(PropertyPath,c=>"0")
                    }),new[] { PropertyPath })
                };

                return theoryList;
            }
        }
    }
}