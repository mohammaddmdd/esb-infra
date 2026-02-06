using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Pichak.AcceptCheque.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.AcceptCheque.Builders.RequestModels
{
    public class BaseRequestModelBuilder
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
                return new TheoryData<InputTest>
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest
            {
                Accept = RandomGenerator.IntegerMaker.Get(0,1),
                AcceptDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss"),
                AcceptDescription = RandomGenerator.StringMaker.Get(250),
                Acceptor = new PureAcceptor
                {
                    IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                    IdType = RandomGenerator.IntegerMaker.Get(),
                    ShahabId = RandomGenerator.StringMaker.GetNumeric(16)
                },
                AcceptorAgent = new PureAcceptorAgent
                {
                    IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                    IdType = RandomGenerator.IntegerMaker.Get(),
                    ShahabId = RandomGenerator.StringMaker.GetNumeric(16)
                },
                SayadId = RandomGenerator.StringMaker.Get(16),
            };
        }
    }
}
