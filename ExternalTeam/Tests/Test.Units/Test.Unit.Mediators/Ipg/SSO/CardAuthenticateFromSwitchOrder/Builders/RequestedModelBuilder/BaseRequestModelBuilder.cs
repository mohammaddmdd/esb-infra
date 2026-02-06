using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.Ipg.CardAuthenticateFromSwitch.Order.Models;
using System;

namespace Test.Unit.Mediators.Ipg.SSO.CardAuthenticateFromSwitchOrder.Builders.RequestedModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson()),
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            var values = Enum.GetValues(typeof(ModernTerminal));

            return new InputRequest()
            {
                CardNumber = ValidTestData.CardNumber,
                Pin2 = RandomGenerator.StringMaker.GetNumeric(5),
                Cvv2 = RandomGenerator.StringMaker.GetNumeric(3),
                ExpireMonth = RandomGenerator.IntegerMaker.Get(1, 12),
                ExpireYear = RandomGenerator.IntegerMaker.Get(0, 99),
                Terminal = (ModernTerminal)values.GetValue(new Random().Next(values.Length))
            };
        }
    }
}
