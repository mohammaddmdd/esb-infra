using Mediator.In.ModernBanking.BeneficiaryAgents.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.ModernBanking.BeneficiaryAgents.Builders
{
    public class ResponseSuccessModel
    {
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

        public static ResponseModel BuildValidModel()
        {

            return new ResponseModel()
            {
                AgentNationalCodes = new List<string>()
                { RandomGenerator.StringMaker.Get(),
                    RandomGenerator.StringMaker.Get(),
                    RandomGenerator.StringMaker.Get() }
            };
        }

        //return 
    }
}
