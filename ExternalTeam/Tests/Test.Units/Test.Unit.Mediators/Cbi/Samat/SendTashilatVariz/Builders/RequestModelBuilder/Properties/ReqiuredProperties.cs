using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatVariz.Builders.RequestModelBuilder.Properties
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
    public class ActCodeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ActCode);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmBedehiKolBnftProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmBedehiKolBnft);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmBedehiKolOrgProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmBedehiKolOrg);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmDirkardProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmDirkard);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmEltezamProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmEltezam);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmMashkukBnftProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmMashkukBnft);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmMashkukOrgProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmMashkukOrg);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmMoavaghBnftProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmMoavaghBnft);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmMoavaghOrgProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmMoavaghOrg);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmSarResidBnftProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmSarResidBnft);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmSarResidOrgProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmSarResidOrg);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class AmSukhtOrgProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.AmSukhtOrg);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class BankCodeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.BankCode);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class RequestNumProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.RequestNum);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class ShobeCodeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ShobeCode);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
}