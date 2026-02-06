using System;
using Mediator.In.Core.RegisterMandateRequest.Models;
using Xunit;

namespace MediatorTests.Public.Core.RegisterMandateRequest
{
    internal class DataGenerator
    {
        public static TheoryData<RequestModel> ExceptionInFlowData
        {
            get
            {
                var data = new TheoryData<RequestModel>()
                {
                   AddEmptyModel(),
                   AddEmptyTransactionId(),
                   AddEmptyReferredDocNo(),
                   AddEmptyReferredDocDate(),
                   AddEmptyIsDebtor(),
                   AddEmptyCustomerNumber(),
                   AddEmptyDebtorIban(),
                   AddEmptyCreditorIban(),
                   AddEmptyNationalCode(),
                   AddEmptyNationality(),
                   AddEmptyRegistrationNo(),
                   AddEmptyBank(),
                   AddEmptyName(),
                   AddEmptyRemainingAmountDepositNumber(),
                   AddEmptyMaxAmount(),
                   AddEmptyPeriod(),
                   AddEmptyReferredDocType(),
                   AddEmptyFromDate(),
                   AddEmptyToDate(),
                 };
                return data;
            }
        }
        private static RequestModel AddEmptyModel()
        {
            return new RequestModel
            {
            };
        }
        private static RequestModel AddEmptyTransactionId()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                ReferredDocNo ="120898ZZ",
                ReferredDocDate ="1399/03/08",
                IsDebtor =true,
                CustomerNumber ="2010",
                DebtorIban ="IR490572001011100010045028",
                CreditorIban ="IR270220180205112452320001",
                NationalCode ="0081068621",
                PostalCode ="11",
                EmailAddress ="ایمیل",
                Nationality ="IRN",
                RegistrationNo ="1",
                Address ="آدرس",
                Bank ="TTBIIRTHXXX",
                Name ="الهام خدابنده لو",
                MobileNumber ="09350533974",
                BranchCode ="1",
                RemainingAmountDepositNumber ="1.10.2010.2",
                MaxAmount ="100",
                Period ="DD_MNTH",
                ReferredDocType ="MSIN",
                FromDate ="1400/11/29",
                ToDate ="1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyReferredDocNo()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyReferredDocDate()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyIsDebtor()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyCustomerNumber()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyDebtorIban()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyCreditorIban()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyNationalCode()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyNationality()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyRegistrationNo()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyBank()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyName()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyRemainingAmountDepositNumber()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyMaxAmount()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyPeriod()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyReferredDocType()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                FromDate = "1400/11/29",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyFromDate()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                ToDate = "1400/12/19",
                CountryCode = "+98"
            };
        }
        private static RequestModel AddEmptyToDate()
        {
            return new RequestModel
            {
                MandateRequestId = "0009875558",
                TransactionId = "za-RRRR1R067",
                ReferredDocNo = "120898ZZ",
                ReferredDocDate = "1399/03/08",
                IsDebtor = true,
                CustomerNumber = "2010",
                DebtorIban = "IR490572001011100010045028",
                CreditorIban = "IR270220180205112452320001",
                NationalCode = "0081068621",
                PostalCode = "11",
                EmailAddress = "ایمیل",
                Nationality = "IRN",
                RegistrationNo = "1",
                Address = "آدرس",
                Bank = "TTBIIRTHXXX",
                Name = "الهام خدابنده لو",
                MobileNumber = "09350533974",
                BranchCode = "1",
                RemainingAmountDepositNumber = "1.10.2010.2",
                MaxAmount = "100",
                Period = "DD_MNTH",
                ReferredDocType = "MSIN",
                FromDate = "1400/11/29",
                CountryCode = "+98"
            };
        }
    }
}