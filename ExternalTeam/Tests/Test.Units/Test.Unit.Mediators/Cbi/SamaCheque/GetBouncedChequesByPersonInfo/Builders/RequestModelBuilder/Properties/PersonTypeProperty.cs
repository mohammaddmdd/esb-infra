using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo.Builders.RequestModelBuilder.Properties
{
    public class PersonTypeProperty : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.PersonType)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.PersonType)}",c=>null)
                    })),
                };
                return theoryData;
            }
        }
    }
}

