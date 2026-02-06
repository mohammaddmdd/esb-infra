using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetBouncedChequesByPersonInfo.Builders.RequestModelBuilder.Properties
{
    public class NationalIdProperty : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },DestructionMethod(string.Empty)),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },DestructionMethod()),
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}")
                    })),
                };
                return theoryData;
            }
        }

        private static string DestructionMethod(object destructType = null)
        {
            return DestructionHelper.DestructObject(ValidModel, new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequest.PersonInfo)}.{nameof(PersonInfo.NationalId)}",c=>destructType)
                    });
        }
    }
}