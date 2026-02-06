using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;
using Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockResult.Models;
using Test.Unit.Shared.Generators;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Internal.Core.BlockDeposit.SiaghSoap.AccountBlockResult.Builders
{
    public class BaseRequestModelBuilder
    {
        public static Response ValidModel { get; }

        public static Response FailedModel { get; }  
        
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            FailedModel = BuildFailedModel();            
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

        public static TheoryData<InputTest> UnSuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt() },FailedModel.ToJson())
                };

                return theoryData;
            }
        }

        private static Response BuildValidModel()
        {
            return new Response()
            { 
                IsSuccess = "true",
                Message=RandomGenerator.StringMaker.Get(),
                RsCode=1,
            };
        }

        private static Response BuildFailedModel()
        {
            return new Response()
            {
                IsSuccess = "false",
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 0,
            };
        }                
    }
}
