using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Models;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatNewTakmili.Builders.RequestModelBuilder.Properties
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
    public class OwnerTypeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.OwnerType);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class PersonCountProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.PersonCount);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class ReceiveGoleProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.ReceiveGole);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class EconomicDtlProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.EconomicDtl);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class UseTypeProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.UseType);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class EconomicPrtProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.EconomicPrt);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class TafkikTasProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.TafkikTas);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
    public class TasResourceProperty : ReqiuredProperty
    {
        protected static string PropertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(x => x.TasResource);
        public static TheoryData<InputTest> InvalidTheories = CreateInvalidTheories(PropertyPath);
    }
}