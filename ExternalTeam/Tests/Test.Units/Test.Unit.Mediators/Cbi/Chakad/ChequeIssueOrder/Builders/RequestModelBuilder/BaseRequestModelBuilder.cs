using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueOrder.Builders
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidModel { get; }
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

        private static InputRequestTest BuildValidModel()
        {
            return new InputRequestTest()
            {

                AccountOwnersNationalCode = new List<string>()
                    {
                       RandomGenerator.StringMaker.GetNumeric(10)
                    },
                Receivers = new List<InputReceiverTest>()
                    {
                        new InputReceiverTest
                        {

                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = ValidTestData.NationalCode,
                            IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                            ShahabId = RandomGenerator.StringMaker.Get(16),
                        }
                    },
                SignersNationalCodelist = new List<InputSignerTest>()
                    {
                        new InputSignerTest
                        {
                            SignerNationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                            SignGrantorNationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                            LegalStamp = RandomGenerator.IntegerMaker.Get(0,1)
                        }
                    },
                Guarantors = new List<InputGuarantorTest>()
                    {
                        new InputGuarantorTest
                        {

                            Name = RandomGenerator.StringMaker.Get(249),
                            IdCode = RandomGenerator.StringMaker.GetNumeric(10),
                            IdType = RandomGenerator.IntegerMaker.Get(1, 3),
                            ShahabId = RandomGenerator.StringMaker.Get(16),
                        }
                    },
                SayadId = ValidTestData.SayadId,
                SerialNo = RandomGenerator.StringMaker.Get(19),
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
                Reason = RandomGenerator.StringMaker.Get(),
                SigningStatus = RandomGenerator.IntegerMaker.Get(),
                TokenType = RandomGenerator.IntegerMaker.Get(),
                CertificateProfileTypeId = RandomGenerator.StringMaker.Get(),
                Holder = RandomGenerator.StringMaker.GetNumeric(10),
                Owner = RandomGenerator.StringMaker.GetNumeric(10),
                RequestId = RandomGenerator.StringMaker.Get(),
                SignerNationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                SignerOrganizationNationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                SignTokenType = RandomGenerator.IntegerMaker.Get(),
            };
        }
    }
}