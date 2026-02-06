using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Models.SubModels;


namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCallbackOrder.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static DigitalSignatureInputRequestTest ValidModel { get; }
        public static ChequeIssueCachedInputRequestTest ChequeIssueCachedInputRequestTest { get; }
        static BaseRequestModelBuilder()
        {
            ValidModel = BuildValidModel();
            ChequeIssueCachedInputRequestTest = BuildChequeIssueCachedInputRequestTest();
        }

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

        private static DigitalSignatureInputRequestTest BuildValidModel()
        {
            return new DigitalSignatureInputRequestTest()
            {
                Signature = RandomGenerator.StringMaker.Get()
            };
        }

        private static ChequeIssueCachedInputRequestTest BuildChequeIssueCachedInputRequestTest()
        {
            return new ChequeIssueCachedInputRequestTest()
            {
                RequestHeaders = new Dictionary<string, string>()
                     {
                         { RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get() },
                         { RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get() },
                         { RandomGenerator.StringMaker.Get(), RandomGenerator.StringMaker.Get() },
                     },
                ChequeIssueInputRequest = new ChequeIssueInputRequestTest()
                {
                    Cheque = new InputChequeTest
                    {
                        AccountOwners = new List<InputAccountOwnerTest>()
                    {
                        new InputAccountOwnerTest
                        {
                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = ValidTestData.NationalCode,
                            IdType = RandomGenerator.IntegerMaker.Get(1,3),
                            ShahabId = ValidTestData.ShahabId
                        }
                    },
                        Receivers = new List<InputReceiverTest>()
                    {
                        new InputReceiverTest
                        {

                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = ValidTestData.NationalCode,
                            IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                            ShahabId = RandomGenerator.StringMaker.Get()
                        }
                    },
                        Signers = new List<InputSignerTest>()
                    {
                        new InputSignerTest
                        {
                            Signer = new InputChequeSignerTest
                            {
                                Name = RandomGenerator.StringMaker.Get(249),
                                IdCode = ValidTestData.NationalCode,
                                IdType = RandomGenerator.IntegerMaker.Get(1,3),
                                ShahabId = ValidTestData.ShahabId
                            },
                            SignGrantor = new InputSignGrantorTest
                            {
                                Name = RandomGenerator.StringMaker.Get(249),
                                IdCode = ValidTestData.NationalCode,
                                IdType = RandomGenerator.IntegerMaker.Get(1,3),
                                ShahabId = ValidTestData.ShahabId
                            },
                            LegalStamp = RandomGenerator.IntegerMaker.Get(0,1)
                        }
                    },
                        Guarantors = new List<InputGuarantorTest>()
                    {
                        new InputGuarantorTest
                        {

                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = ValidTestData.NationalCode,
                            IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                            ShahabId = RandomGenerator.StringMaker.Get()
                        }
                    },
                        SayadId = ValidTestData.SayadId,
                        SerialNo = RandomGenerator.StringMaker.Get(),
                        SeriesNo = RandomGenerator.StringMaker.Get(9),
                        FromIban = RandomGenerator.StringMaker.Get(26),
                        Amount = 1234567890123456,
                        DueDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMdd"),
                        Description = RandomGenerator.StringMaker.Get(),
                        ToIban = RandomGenerator.StringMaker.Get(26),
                        BankCode = RandomGenerator.IntegerMaker.Get(0, 9).ToString().PadLeft(2),
                        BranchCode = RandomGenerator.IntegerMaker.Get(0, 9).ToString().PadLeft(7),
                        ChequeType = RandomGenerator.IntegerMaker.Get(),
                        ChequeMedia = RandomGenerator.IntegerMaker.Get(),
                        Currency = RandomGenerator.IntegerMaker.Get(),
                        Reason = RandomGenerator.StringMaker.Get()
                    },
                    Sign = new InputSignTest
                    {
                        Cms = RandomGenerator.StringMaker.Get(),
                        SigningStatus = RandomGenerator.IntegerMaker.Get(),
                        SignerShahabId = ValidTestData.ShahabId,
                        TokenType = RandomGenerator.IntegerMaker.Get(),
                        SignerOrganizationShahabId = RandomGenerator.StringMaker.Get(),
                        LegalStamp = RandomGenerator.IntegerMaker.Get(0, 1),
                        SignDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss")
                    }
                }
            };
        }
    }
}