using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendOrginalAmountForTashilat.Builders.RequestModelBuilder.Properties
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
    public class BankCodeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.BankCode);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class ShobeCodeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ShobeCode);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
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
    public class OrginalAmountProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.OrginalAmount);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class BenefitAmountProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.BenefitAmount);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class PaymentAmountProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.PaymentAmount);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class PaymentCountProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.PaymentCount);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class VarizTypeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.VarizType);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class ContractTypeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ContractType);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
}