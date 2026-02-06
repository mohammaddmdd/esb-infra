using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Test.Unit.Mediators.Core.Cheque.SendDigitalChequeBookRequest.Models;

namespace Test.Unit.Mediators.Core.Cheque.SendDigitalChequeBookRequest.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestModelSSOTest ValidModel { get; }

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

        private static InputRequestModelSSOTest BuildValidModel()
        {
            return new InputRequestModelSSOTest()
            {
                RequestId = RandomGenerator.IntegerMaker.Get().ToString(),
                TrackingCode = RandomGenerator.StringMaker.Get()
            };
        }
    }
}