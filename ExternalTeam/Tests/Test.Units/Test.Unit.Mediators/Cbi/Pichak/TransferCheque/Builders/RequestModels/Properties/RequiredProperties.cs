using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.RequestModels.Properties
{
    public class RequiredProperties : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> CreatePublicTheories(string propertyPath)
        {
            var theoryData = new TheoryData<InputTest>()
            {
                InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                {
                    DestructionSetting.Set(propertyPath)
                }),new [] {propertyPath}),
                InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                {
                    DestructionSetting.Set(propertyPath,c=>null)
                }), new[] {propertyPath}),
                InputTest.Set(new []{ RsCodeResource.EmptyField.ToSafeInt() },
                DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                {
                    DestructionSetting.Set(propertyPath ,c=> string.Empty)
                }),new [] {propertyPath})
            };

            return theoryData;
        }

        public static TheoryData<InputTest> CreatePublicTheories_WithOutEmpty(string propertyPath)
        {
            var theoryData = new TheoryData<InputTest>()
            {
                InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                {
                    DestructionSetting.Set(propertyPath)
                }),new [] {propertyPath}),
                InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                {
                    DestructionSetting.Set(propertyPath,c=>null)
                }), new[] {propertyPath}),                                
            };

            return theoryData;
        }
    }

    public class HolderProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(c=>c.Holder);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories_WithOutEmpty(propertyPath);
    }
    
    public class HolderIdCodeProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(c => c.Holder.IdCode);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories(propertyPath);
    }

    public class HolderIdTypeProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(c => c.Holder.IdType);
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories_WithOutEmpty(propertyPath);
    }

    public class ReceiversProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(c => c.Receivers);
        public static TheoryData<InputTest> ValidTheories = CreatePublicTheories(propertyPath);
    }

    public class ReceiversIdCodeProperty : RequiredProperties
    {        
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories("Receivers[0].IdCode");
    }

    public class ReceiversIdTypeProperty : RequiredProperties
    {
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories_WithOutEmpty("Receivers[0].IdType");
    }

    public class SignersProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(c => c.Signers);
        public static TheoryData<InputTest> InValidTheories = CreatePublicTheories_WithOutEmpty(propertyPath);
    }

    public class SignerProperty : RequiredProperties
    {        
        public static TheoryData<InputTest> InValidTheories = CreatePublicTheories_WithOutEmpty("Signers[0].Signer");
    }

    public class SignerIdCodeProperty : RequiredProperties
    {        
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories("Signers[0].Signer.IdCode");
    }

    public class SignerIdTypeProperty : RequiredProperties
    {        
        public static TheoryData<InputTest> InvalidTheories = CreatePublicTheories_WithOutEmpty("Signers[0].Signer.IdType");
    }

    public class GiveBackProperty : RequiredProperties
    {
        protected static string propertyPath = PropertyPathHelper.GetFullPath<InputRequestTest>(c => c.GiveBack);
        public static TheoryData<InputTest> ValidTheories = CreatePublicTheories(propertyPath);
    }
}
