using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.RequestModels;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Pichak.AcceptCheque.Models;
using Xunit;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.Properties
{
    public class SayadId : BaseRequestModelBuilder
    {

        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                return new TheoryData<InputTest>
                {

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.SayadId)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.EmptyField.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.SayadId)}", c=>string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.SayadId)}", c=>null)
                    })),

                    //InputTest.Set(new [] { RsCodeResource.InvalidBase64Length.ToSafeInt() },
                    //DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    //{
                    //     DestructionSetting.Set($"{nameof(InputRequest.SayadId)}", c=> RandomGenerator.StringMaker.GetNumeric(10))
                    //})),
                };
            }
        }

    }
}
