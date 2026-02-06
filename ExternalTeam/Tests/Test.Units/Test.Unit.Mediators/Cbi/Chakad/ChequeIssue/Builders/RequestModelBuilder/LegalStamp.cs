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
    public class LegalStamp : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Sign)}.{nameof(InputSign.LegalStamp)}", c => RandomGenerator.IntegerMaker.Get(10,30))
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Sign)}.{nameof(InputSign.LegalStamp)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.Sign)}.{nameof(InputSign.LegalStamp)}", c => null)
                    })),

                    //InputTest.Set(new [] { RsCodeResource.InvalidValue.ToSafeInt() },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.Cheque)}.{nameof(InputCheque.Signers)}.{nameof(InputChequeSigner.LegalStamp)}", c => RandomGenerator.IntegerMaker.Get(10,30))
                    //})),

                    //InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.Cheque)}.{nameof(InputCheque.Signers)}.{nameof(InputChequeSigner.LegalStamp)}")
                    //})),

                    //InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.Cheque)}.{nameof(InputCheque.Signers)}.{nameof(InputChequeSigner.LegalStamp)}", c => null)
                    //})),
                };

                return theoryData;
            }
        }
    }
}
