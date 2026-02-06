using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using System.Collections.Generic;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Models;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Builders.RequestModelBuilder
{
    public class BaseRequestModelBuilder
    {
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
        }

        public static InputRequestTest ValidModel { get; }
        public static TheoryData<InputTest> SuccessModel
        {
            get
            {
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {
                Transfer = GetTransfer()                
            };
        }

        private static TransferTest GetTransfer()
        {
            return new TransferTest
            {
                AcceptTransfer = RandomGenerator.IntegerMaker.Get(),
                GiveBack = RandomGenerator.IntegerMaker.Get(),
                Holder = GetHolder(),
                Receivers = GetReceivers(),
                Signers = GetSigners(),
                SayadId = RandomGenerator.StringMaker.GetNumeric(16),
                Description = RandomGenerator.StringMaker.Get(250),
                ToIban = RandomGenerator.StringMaker.Get(26),
                Reason = RandomGenerator.StringMaker.Get(4)
            };
        }

        private static List<ChequeSignerTest> GetSigners()
        {
            var signers = new List<ChequeSignerTest>();

            for (int i = 0; i < 3; i++)
            {
                signers.Add(
                        new ChequeSignerTest
                        {
                            Signer = new RealSignerTest
                            {
                                IdCode = ValidTestData.NationalCode,
                                IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                                ShahabId = RandomGenerator.StringMaker.GetNumeric(16)
                            },
                            LegalStamp = RandomGenerator.IntegerMaker.Get(0, 1)
                        }
                    );
            }
            return signers;
        }

        private static List<ReceiverTest> GetReceivers()
        {
            var receivers = new List<ReceiverTest>();

            for (int i = 0; i < 3; i++)
            {
                receivers.Add(new ReceiverTest
                {

                    Name = RandomGenerator.StringMaker.Get(249),
                    IdCode = ValidTestData.NationalCode,
                    IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                    ShahabId = RandomGenerator.StringMaker.GetNumeric(16)
                });
            }
            return receivers;
        }

        private static HolderTest GetHolder()
        {
            return new HolderTest
            {
                IdCode = ValidTestData.NationalCode,
                IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                ShahabId = ValidTestData.ShahabId
            };
        }        
    }
}
