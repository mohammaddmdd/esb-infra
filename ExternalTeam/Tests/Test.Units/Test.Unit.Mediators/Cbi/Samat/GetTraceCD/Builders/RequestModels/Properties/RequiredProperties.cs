using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Builders.RequestModels.Properties
{
    public class RequiredProperties : RequestModelBuilder
    {
        public static TheoryData<InputTest> CreatePublicTheories(string propertyPath)
        {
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
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set(propertyPath,c=>string.Empty)
                    }),new[] { propertyPath })
            };
            return theoryData;
        }        
    }

    public class BankCodeProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.bankCode);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class ShobeCodeProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.shobeCode);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class CustomerProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.customer);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class CustomerTypeProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.customer.CustomerType);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }    

    public class NationalCdProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.customer.NationalCd);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class LegalIdProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.customer.LegalId);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class ShahabCdProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.customer.ShahabCd);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class SexProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.customer.Sex);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class ExceptionFlagProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.exceptionFlag);
        public static TheoryData<InputTest> ValidTheories = CreatePublicTheories(propertyPath);
    }

    public class MaliatEstNoProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.maliatEstNo);
        public static TheoryData<InputTest> ValidTheories = CreatePublicTheories(propertyPath);
    }

    public class OrginalAmountProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.orginalAmount);
        public static TheoryData<InputTest> ValidTheories = CreatePublicTheories(propertyPath);
    }

    public class NerkhArzProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.nerkhArz);
        public static TheoryData<InputTest> ValidTheories = CreatePublicTheories(propertyPath);
    }
}
