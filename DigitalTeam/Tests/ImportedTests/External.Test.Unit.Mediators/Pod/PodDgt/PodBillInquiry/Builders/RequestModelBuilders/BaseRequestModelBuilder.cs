using Mediator.Dgt.PodDgt.PodBillInquiry.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.PodDgt.PodBillInquiry.Builders.RequestModelBuilders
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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }
        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Type = RandomGenerator.StringMaker.Get(5),
                Parameter = RandomGenerator.StringMaker.GetNumeric(11),
                Info = RandomGenerator.StringMaker.Get(0),
                SecondParameter = RandomGenerator.StringMaker.Get(0),
            };
        }
    }
}
