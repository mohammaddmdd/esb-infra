using System;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.GetInvoiceListBrief.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Pod.Ipg.GetInvoiceListBrief.Builders.RequestModelBuilders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequest ValidModel { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static TheoryData<string> ValidInputRequestString
        {
            get
            {
                var theoryData = new TheoryData<string>()
                {
                    @$"{{""UserId"":""178762"",""Offset"":0,""Size"":10}}"
                };

                return theoryData;
            }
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
                Size = RandomGenerator.IntegerMaker.Get(),
                Offset = RandomGenerator.IntegerMaker.Get(),
                LastId = RandomGenerator.StringMaker.GetNumeric(3),
                FirstId = RandomGenerator.StringMaker.GetNumeric(3),
                FromDate = RandomGenerator.StringMaker.GetDateTimeNow("yyyy/MM/dd HH:mm:ss"),
                IsCanceled = true,
            };
        }
    }
}
