using System.Collections.Generic;
using Test.Unit.Infrastructure;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.SubModels;
using Test.Unit.Shared.Generators;
using Test.Unit.Shared.Models;
using Test.Unit.Shared.Resources;
using Xunit;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Builders.RequestModels
{
    public class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; set; }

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
                    InputTest.Set(new []{ RsCodeResource.SuccessResult.ToSafeInt() },ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                Holder = new PureHolderInputTest()
                {
                    IdCode = RandomGenerator.StringMaker.Get(),
                    IdType = RandomGenerator.IntegerMaker.Get(),
                    ShahabId = RandomGenerator.StringMaker.Get(16),
                },
                Receivers = new List<PureReceiverInputTest>
                {
                    new PureReceiverInputTest
                    {
                        IdCode=RandomGenerator.StringMaker.Get(),
                        IdType=RandomGenerator.IntegerMaker.Get(),
                        ShahabId= RandomGenerator.StringMaker.Get(16),
                        Name=RandomGenerator.StringMaker.Get(50)
                    }
                },
                Signers = new List<PureSignerInputTest>
                {
                    new PureSignerInputTest
                    {
                        LegalStamp=RandomGenerator.IntegerMaker.Get(0,9),
                        Signer = new NaturalSignerInputTest
                        {
                            IdCode=RandomGenerator.StringMaker.Get(),
                            IdType=RandomGenerator.IntegerMaker.Get(),
                            ShahabId= RandomGenerator.StringMaker.Get(16),
                            Name=RandomGenerator.StringMaker.Get(50)
                        }
                    },
                    new PureSignerInputTest
                    {
                        LegalStamp=RandomGenerator.IntegerMaker.Get(0,9),
                        Signer = new NaturalSignerInputTest
                        {
                            IdCode=RandomGenerator.StringMaker.Get(),
                            IdType=RandomGenerator.IntegerMaker.Get(),
                            ShahabId= RandomGenerator.StringMaker.Get(16),
                            Name=RandomGenerator.StringMaker.Get(50)
                        }
                    }
                },
                SayadId = RandomGenerator.StringMaker.Get(16),
                AcceptTransfer = RandomGenerator.IntegerMaker.Get(0, 1),
                GiveBack = RandomGenerator.IntegerMaker.Get(),
                Description = RandomGenerator.StringMaker.Get(50),
                ToIban = RandomGenerator.StringMaker.Get(26),
                Reason = RandomGenerator.StringMaker.Get(4),
            };
        }
    }
}
