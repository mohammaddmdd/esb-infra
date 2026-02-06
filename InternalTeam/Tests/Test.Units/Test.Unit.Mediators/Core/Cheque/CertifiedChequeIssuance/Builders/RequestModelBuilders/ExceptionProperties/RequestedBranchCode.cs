using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Models;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Core.Cheque.CertifiedChequeIssuance.Builders.RequestModelBuilders.ExceptionProperties
{
    public class RequestedBranchCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RequestedBranchCode)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RequestedBranchCode)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RequestedBranchCode)}", c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RequestedBranchCode)}", c => " ")
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RequestedBranchCode)}", c => RandomGenerator.StringMaker.Get())
                    }))
                };

                return theoryData;
            }
        }
    }
}