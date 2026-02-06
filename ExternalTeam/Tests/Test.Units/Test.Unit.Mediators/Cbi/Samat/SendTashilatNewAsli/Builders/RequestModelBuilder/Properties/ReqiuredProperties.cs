using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewAsli.Builders.RequestModelBuilder.Properties
{
    public class ReqiuredProperty : RequestModelBuilder
    {
        public static TheoryData<InputTest> CreateInvalidTheories(string propertyPath)
        {
            var theoryList = new TheoryData<InputTest>()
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
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>string.Empty)
                    }),new[] { propertyPath })
                };

            return theoryList;
        }
    }
    public class RequestNumProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.RequestNum);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class ArzCodeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ArzCode);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class ArzRateProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ArzRate);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class BenefitAmProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.BenefitAm);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class BenefitRateProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.BenefitRate);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class GovermentAmProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.GovermentAm);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class BankThdAmProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.BankThdAm);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class GhrTypeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.GhrType);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class ArzTasTypeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ArzTasType);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class EstemhalTypeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.EstemhalType);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
}