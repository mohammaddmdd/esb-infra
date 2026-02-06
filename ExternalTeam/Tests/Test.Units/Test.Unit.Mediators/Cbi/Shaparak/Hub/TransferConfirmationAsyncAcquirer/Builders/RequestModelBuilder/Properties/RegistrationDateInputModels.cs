using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Resources;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Models;

namespace Test.Unit.Mediators.Cbi.Shaparak.Hub.TransferConfirmationAsyncAcquirer.Builders.RequestModelBuilder.Properties
{
    internal class RegistrationDateInputModels : BaseRequestModelBuilder
    {
        public static TheoryData<InputTest> ValidModels
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RegistrationDate)}")
                    }),new []{ nameof(InputRequestTest.RegistrationDate) }),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RegistrationDate)}", c => null)
                    }),new []{ nameof(InputRequestTest.RegistrationDate) }),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(InputRequestTest.RegistrationDate)}", c => string.Empty)
                    }),new []{ nameof(InputRequestTest.RegistrationDate) }),
                };

                return theoryData;
            }
        }
    }
}