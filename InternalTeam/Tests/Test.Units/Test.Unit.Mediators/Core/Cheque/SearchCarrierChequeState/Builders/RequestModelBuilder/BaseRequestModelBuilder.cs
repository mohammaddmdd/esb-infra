using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Models;

namespace Test.Unit.Mediators.Core.Cheque.SearchCarrierChequeState.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModel ValidModel { get; }

        public static DispatcherMessage dispatcherMessage { get; set; }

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
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt()},ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestModel BuildValidModel()
        {
            return new InputRequestModel()
            {
                NationalCode = RandomGenerator.StringMaker.GetNumeric(5),
                Ascension = RandomGenerator.BoolMaker.Get()
            };
        }
    }
}