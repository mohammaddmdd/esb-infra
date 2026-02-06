using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Helpers;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Mediator.Ipg.BillPayment.Models;
using Xunit;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Ipg.BillPayment.Builders.RequestModels
{
    public class Terminal : BaseRequestModelBuilder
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
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Terminal)}", c=>string.Empty)
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Terminal)}")
                    })),

                    InputTest.Set(new [] { RsCodeResource.WrongInputParameters.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Terminal)}", c => null)
                    })),

                    InputTest.Set(new [] { RsCodeResource.InvalidTerminalType.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Terminal)}", c => RandomGenerator.StringMaker.Get())
                    })),

                    InputTest.Set(new [] { RsCodeResource.Cvv2IsEmpty.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Terminal)}", c => "Kiosk"),
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Cvv2)}", c => string.Empty),
                    })),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Terminal)}", c => "Kiosk"),
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.ExpireMonth)}", c => string.Empty),
                    })),

                    InputTest.Set(new [] { RsCodeResource.RequiredParameterIsNotEntered.ToSafeInt() },
                    DestructionHelper.DestructObject(ValidModel,new List<DestructionSetting>()
                    {
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.Terminal)}", c => "Kiosk"),
                         DestructionSetting.Set($"{nameof(BillPaymentRequest.ExpireYear)}", c => string.Empty),
                    })),
                };

                return theoryData;
            }
        }       
    }
}
