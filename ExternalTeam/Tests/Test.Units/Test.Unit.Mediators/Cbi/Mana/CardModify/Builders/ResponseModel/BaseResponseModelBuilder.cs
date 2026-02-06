using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Shares;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models;
using Test.Unit.Mediators.Cbi.Mana.CardModify.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Mana.CardModify.Builders.ResponseModel
{
    public class BaseResponseModelBuilder
    {
        public SuccessResponseTest SuccessTestModel { get; }
        public UnsuccessResponseTest UnsuccessTestNahab { get; }
        public UnsuccessResponseTest UnsuccessTestInvalidFormat { get; }
        public UnsuccessResponseTest UnsuccessTestInexistHost { get; }
        public UnsuccessResponseTest UnsuccessTestSyatematicError { get; }
        public UnsuccessResponseTest UnsuccessTestTimeOut { get; }

        public BaseResponseModelBuilder()
        {
            SuccessTestModel = BuildSuccessModel();
            UnsuccessTestNahab = BuildUnsuccessModelNahab();
            UnsuccessTestInvalidFormat = BuildUnsuccessModelInvalidFormat();
            UnsuccessTestInexistHost = BuildUnsuccessInexistHost();
            UnsuccessTestSyatematicError = BuildUnsuccessSyatematicError();
            UnsuccessTestTimeOut = BuildUnsuccessTimeOutError();
        }

        private SuccessResponseTest BuildSuccessModel()
        {
            return new SuccessResponseTest
            {
                Status = MediatorConstTest.SuccessState,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new SuccessResultResponseTest
                {
                    Trace = RandomGenerator.StringMaker.Get(),
                }
            };
        }

        private UnsuccessResponseTest BuildUnsuccessModelNahab()
        {
            return new UnsuccessResponseTest
            {
                Status = (int)ManaStatusCodeTypeTest.Business,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<UnsuccessResultResponseTest>() { new UnsuccessResultResponseTest { Code = MediatorConstTest.InvalidPerson, Values = new List<object>() { MediatorConstTest.NAHAB2 }} }
            };
        }
        private UnsuccessResponseTest BuildUnsuccessModelInvalidFormat()
        {
            return new UnsuccessResponseTest
            {
                Status = (int)ManaStatusCodeTypeTest.Business,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<UnsuccessResultResponseTest>() { new UnsuccessResultResponseTest { Code = MediatorConstTest.InvalidFormat, Param = MediatorConstTest.Accounts, Values = new List<object>() { RandomGenerator.IntegerMaker.Get() }, Description = RandomGenerator.StringMaker.Get() } }
            };
        }

        private UnsuccessResponseTest BuildUnsuccessInexistHost()
        {
            return new UnsuccessResponseTest
            {
                Status = (int)ManaStatusCodeTypeTest.Autentication,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<UnsuccessResultResponseTest>()
            };
        }

        private UnsuccessResponseTest BuildUnsuccessSyatematicError()
        {
            return new UnsuccessResponseTest
            {
                Status = (int)ManaStatusCodeTypeTest.InternalServerError,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<UnsuccessResultResponseTest>()
            };
        }
        private UnsuccessResponseTest BuildUnsuccessTimeOutError()
        {
            return new UnsuccessResponseTest
            {
                Status = (int)ManaStatusCodeTypeTest.TimeOut,
                Description = RandomGenerator.StringMaker.Get(),
                Result = new List<UnsuccessResultResponseTest>()
            };
        }
    }
}
