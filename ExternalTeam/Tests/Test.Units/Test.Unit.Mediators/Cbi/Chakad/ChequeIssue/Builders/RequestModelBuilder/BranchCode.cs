using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssue.Builders.RequestModelBuilder
{
    public class BranchCode : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Cheque)}.{nameof(InputCheque.BranchCode)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Cheque)}.{nameof(InputCheque.BranchCode)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Cheque)}.{nameof(InputCheque.BranchCode)}", c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Cheque)}.{nameof(InputCheque.BranchCode)}", c => RandomGenerator.StringMaker.Get(8))
                    })),
                };

                return theoryData;
            }
        }
    }
}
