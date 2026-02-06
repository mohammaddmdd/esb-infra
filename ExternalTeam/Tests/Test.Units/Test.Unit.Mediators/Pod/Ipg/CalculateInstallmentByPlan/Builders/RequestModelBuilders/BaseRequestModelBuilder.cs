using System;
using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models;
using Test.Unit.Shared.Helpers;

namespace Test.Unit.Mediators.Pod.Ipg.CalculateInstallmentByPlan.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        public static InputRequest InValidModel { get; }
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
       
        private static InputRequest BuildValidModel()
        {
           
            return new InputRequest()
            {
                UserId = RandomGenerator.StringMaker.Get(),
                BreathingPeriodCount = RandomGenerator.StringMaker.Get(),
                BreathingPeriodType = RandomGenerator.StringMaker.Get(),
                ContractId = RandomGenerator.StringMaker.Get(),
                Id = RandomGenerator.StringMaker.Get(),
                PrimaryAmount = RandomGenerator.StringMaker.Get(),
                TotalAmount = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
