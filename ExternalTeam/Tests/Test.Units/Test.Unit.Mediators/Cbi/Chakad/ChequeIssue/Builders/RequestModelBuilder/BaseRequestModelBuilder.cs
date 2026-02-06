using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Mediator.Ex.Chakad.ChequeIssue.Models.InputRequestModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssue.Builders
{
    public abstract class BaseRequestModelBuilder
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
                var theoryData = new TheoryData<InputTest>()
                {
                    InputTest.Set(new [] { RsCodeResource.SuccessResult.ToSafeInt() }, ValidModel.ToJson())
                };

                return theoryData;
            }
        }

        private static InputRequest BuildValidModel()
        {
            return new InputRequest()
            {
                Cheque = new InputCheque
                {
                    AccountOwners = new List<InputAccountOwner>()
                    {
                        new InputAccountOwner
                        {
                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = ValidTestData.NationalCode,
                            IdType = RandomGenerator.IntegerMaker.Get(1,3),
                            ShahabId = ValidTestData.ShahabId
                        }
                    },
                    Receivers = new List<InputReceiver>()
                    {
                        new InputReceiver
                        {

                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = ValidTestData.NationalCode,
                            IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                            ShahabId = ""
                        }
                    },
                    Signers = new List<InputChequeSigner>()
                    {
                        new InputChequeSigner
                        {
                            Signer = new InputRealSigner
                            {
                                Name = RandomGenerator.StringMaker.Get(249),
                                IdCode = ValidTestData.NationalCode,
                                IdType = RandomGenerator.IntegerMaker.Get(1,3),
                                ShahabId = ValidTestData.ShahabId
                            },
                            SignGrantor = new InputSignGrantor
                            {
                                Name = RandomGenerator.StringMaker.Get(249),
                                IdCode = ValidTestData.NationalCode,
                                IdType = RandomGenerator.IntegerMaker.Get(1,3),
                                ShahabId = ValidTestData.ShahabId
                            },
                            LegalStamp = RandomGenerator.IntegerMaker.Get(0,1)
                        }
                    },
                    Guarantors = new List<InputGuarantor>()
                    {
                        new InputGuarantor
                        {

                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = ValidTestData.NationalCode,
                            IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                            ShahabId = ""
                        }
                    },
                    SayadId = ValidTestData.SayadId,
                    SerialNo = "12345678901234567890",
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
                    Reason = ""
                },
                Sign = new InputSign
                {
                    Cms = RandomGenerator.StringMaker.Get(),
                    SigningStatus = RandomGenerator.IntegerMaker.Get(),
                    SignerShahabId = ValidTestData.ShahabId,
                    TokenType = RandomGenerator.IntegerMaker.Get(),
                    SignerOrganizationShahabId = "",
                    LegalStamp = RandomGenerator.IntegerMaker.Get(0, 1),
                    SignDate = RandomGenerator.StringMaker.GetPerisanDateTime("yyyyMMddHHmmss")
                }
            };
        }
    }
}