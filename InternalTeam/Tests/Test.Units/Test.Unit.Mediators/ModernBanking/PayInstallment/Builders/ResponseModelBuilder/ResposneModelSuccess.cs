using Mediator.In.ModernBanking.PayInstallment.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.PayInstallment.Builders.ResponseModelBuilder
{
    public class ResposneModelSuccess
    {
        public ResponseModel SuccessModel { get; set; }

        public ResposneModelSuccess()
        {
            SuccessModel = BuildValidModel();
        }

        public static TheoryData<InputTest> ValidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, BuildValidModel().ToJson())
                };

                return theoryData;
            }

        }

        public static TheoryData<InputTest> InvalidModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.UnknownError.ToSafeInt()},BuildInvalidModel().ToJson())
                };
                return theoryData; 
            }
        }

        public static ResponseModel BuildInvalidModel()
        {
            return new ResponseModel()
            {
                code = RandomGenerator.StringMaker.Get(4),
                message = RandomGenerator.StringMaker.Get()
            };
        }

        public static ResponseModel BuildValidModel()
        {
            return new ResponseModel() { 
            LoanNumber = RandomGenerator.StringMaker.Get(), 
            PaidAmount= RandomGenerator.StringMaker.Get(),    
            RequestId= RandomGenerator.StringMaker.GetGuid(),
            SourceDepositNumber = RandomGenerator.StringMaker.Get(), 
            TransactionDate= RandomGenerator.StringMaker.GetGuid(),        
            }; 
        }
    }
}
