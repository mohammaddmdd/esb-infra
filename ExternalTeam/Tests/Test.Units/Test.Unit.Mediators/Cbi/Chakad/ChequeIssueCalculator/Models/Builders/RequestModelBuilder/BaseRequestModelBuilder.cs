using Xunit;
using Test.Unit.Shared.Models;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;
using Test.Unit.Shared.Generators;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models;
using Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeIssueCalculator.Models.Builders.RequestModelBuilder
{
    public abstract class BaseRequestModelBuilder
    {
        public static InputRequestTest ValidChequeIssueModel { get; }
        public static InputSearchCustomerByNumberTest ValidInputSearchCustomerByNumberSuccessModel { get; }
        public static InputSearchCustomerByNumberTest ValidInputSearchCustomerByNumberFailedModel { get; }
        public static InputSearchCustomerByNumberTest ValidInputSearchCustomerByNumberUnsuccessModel { get; }
        public static InputQueueTest ValidInputQueueTestSuccessModel { get; }
        public static InputQueueTest ValidInputQueueTestFailedModel { get; }
        public static InputQueueTest ValidInputQueueTestUnsuccessModel { get; }

        static BaseRequestModelBuilder()
        {
            ValidChequeIssueModel = BuildValidChequeIssueModel();
            ValidInputSearchCustomerByNumberSuccessModel = BuildValidInputSearchCustomerByNumberSuccessModel();
            ValidInputSearchCustomerByNumberFailedModel = BuildValidInputSearchCustomerByNumberFailedModel();
            ValidInputQueueTestSuccessModel = BuildValidInputQueueTestSuccessModel();
            ValidInputQueueTestFailedModel = BuildValidInputQueueTestFailedModel();
            ValidInputSearchCustomerByNumberUnsuccessModel = buildValidInputSearchCustomerByNumberUnsuccessModel();
            ValidInputQueueTestUnsuccessModel = BuildValidInputQueueTestUnsuccessModel();
        }

        private static InputRequestTest BuildValidChequeIssueModel()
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
                CertificateProfileTypeId = RandomGenerator.StringMaker.Get(),
                Holder = RandomGenerator.StringMaker.GetNumeric(10),
                Owner = RandomGenerator.StringMaker.GetNumeric(10),
                RequestId = RandomGenerator.StringMaker.Get(),
                SignerNationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                SignerOrganizationNationalCode = RandomGenerator.StringMaker.GetNumeric(10),
                SignTokenType = RandomGenerator.IntegerMaker.Get(),
            };
        }

        private static InputQueueTest BuildValidInputQueueTestSuccessModel()
        {
            return new InputQueueTest()
            {
                Body = ValidInputSearchCustomerByNumberSuccessModel.ToJson()
            };
        }

        private static InputQueueTest BuildValidInputQueueTestFailedModel()
        {
            return new InputQueueTest()
            {
                Body = ValidInputSearchCustomerByNumberFailedModel.ToJson()
            };
        }
        private static InputQueueTest BuildValidInputQueueTestUnsuccessModel()
        {
            return new InputQueueTest()
            {
                Body = ValidInputSearchCustomerByNumberUnsuccessModel.ToJson()
            };
        }

        private static InputSearchCustomerByNumberTest BuildValidInputSearchCustomerByNumberSuccessModel()
        {
            var resultData = new List<SearchCustomerByNumberResultsDataTest>();
            for (int i = 0; i < 5; i++)
            {
                resultData.Add(new SearchCustomerByNumberResultsDataTest()
                {
                    IsSuccess = true,
                    Message = RandomGenerator.StringMaker.Get(),
                    RsCode = 1,
                    ResultData = new SearchCustomerByNumberResultDataTest()
                    {
                        CustomerType = RandomGenerator.StringMaker.Get(),
                        FirstName = RandomGenerator.StringMaker.Get(),
                        LastName = RandomGenerator.StringMaker.Get(),
                        NationalCode = RandomGenerator.StringMaker.Get(),
                        Shahab = RandomGenerator.StringMaker.Get()
                    }
                });
            }

            return new InputSearchCustomerByNumberTest()
            {

                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 1,
                ResultData = resultData
            };
        }

        private static InputSearchCustomerByNumberTest BuildValidInputSearchCustomerByNumberFailedModel()
        {
            return new InputSearchCustomerByNumberTest()
            {
                IsSuccess = true,
                Message = RandomGenerator.StringMaker.Get(),
                RsCode = 1,
                ResultData = new List<SearchCustomerByNumberResultsDataTest>()
                {
                     new SearchCustomerByNumberResultsDataTest()
                     {
                          IsSuccess = true,
                          Message = RandomGenerator.StringMaker.Get(),
                          RsCode = 1,
                          ResultData = new SearchCustomerByNumberResultDataTest()
                          {
                               CustomerType = RandomGenerator.StringMaker.Get(),
                               FirstName = RandomGenerator.StringMaker.Get(),
                               LastName = RandomGenerator.StringMaker.Get(),
                               NationalCode = RandomGenerator.StringMaker.Get(),
                               Shahab = RandomGenerator.StringMaker.Get()
                          }
                     },
                     new SearchCustomerByNumberResultsDataTest()
                     {
                          IsSuccess = false,
                          Message = RandomGenerator.StringMaker.Get(),
                          RsCode = RandomGenerator.IntegerMaker.Get()
                     },
                     new SearchCustomerByNumberResultsDataTest()
                     {
                          IsSuccess = false,
                          Message = RandomGenerator.StringMaker.Get(),
                          RsCode = RandomGenerator.IntegerMaker.Get()
                     },
                     new SearchCustomerByNumberResultsDataTest()
                     {
                          IsSuccess = false,
                          Message = RandomGenerator.StringMaker.Get(),
                          RsCode = RandomGenerator.IntegerMaker.Get()
                     },
                     new SearchCustomerByNumberResultsDataTest()
                     {
                          IsSuccess = true,
                          Message = RandomGenerator.StringMaker.Get(),
                          RsCode = 1,
                          ResultData = new SearchCustomerByNumberResultDataTest()
                          {
                               CustomerType = RandomGenerator.StringMaker.Get(),
                               FirstName = RandomGenerator.StringMaker.Get(),
                               LastName = RandomGenerator.StringMaker.Get(),
                               NationalCode = RandomGenerator.StringMaker.Get(),
                               Shahab = RandomGenerator.StringMaker.Get()
                          }
                     },
                }
            };
        }

        public static InputSearchCustomerByNumberTest buildValidInputSearchCustomerByNumberUnsuccessModel()
        {
            return new InputSearchCustomerByNumberTest()
            {
                IsSuccess = false,
                RsCode = RandomGenerator.IntegerMaker.Get(),
                Message = RandomGenerator.StringMaker.Get()
            };
        }
    }
}