using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetClearedChequesByPersonInfo.Builders.RequestModelBuilder
{
    public class NationalId : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}", c => null)
                    })),
                };

                return theoryData;
            }
        }

        public static TheoryData<InputTest> StringInvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}", c => string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructJson(StringValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}", c => null)
                    })),
                };

                return theoryData;
            }
        }
    }
}
