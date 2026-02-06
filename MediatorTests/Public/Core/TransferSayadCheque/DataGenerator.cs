using Mediator.In.Core.TransferSayadCheque.Models;
using System.Collections.Generic;
using Xunit;

namespace MediatorTests.Public.Core.TransferSayadCheque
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
                   AddEmptySayadId(),
                   AddEmptyChequeNumber(),
                   AddEmptyAmount(),
                   AddNonNumericAmount(),
                   AddEmptyChequeDate(),
                   AddNotDateFormatChequeDate(),
                   AddEmptyChequeType(),
                   AddEmptyChequeMedia(),
                   AddEmptyAcquireIban(),
                   AddEmptyCarrierNationalCode(),
                   AddNonNumericCarrierNationalCode(),
                   AddEmptyCarrierNationality(),
                   AddEmptyRearImage(),
                   AddEmptyFrontImage(),
                   AddEmptyNationalityCode(),
                   AddEmptyNationalCode(),
                   AddNon16DigitsShahabCode(),
                   AddEmptyAcquires(),
                   AddRequestWithoutRealCustomer()
                };
                return data;
            }
        }

        private static RequestModel AddEmptyModel()
        {
            return new RequestModel { };
        }

        private static RequestModel AddEmptySayadId()
        {
            return new RequestModel
            {
                SayadId = "",
                ChequeNumber = "388/72",
                Amount = "10000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire>{ new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyChequeNumber()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "",
                Amount = "10000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyAmount()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddNonNumericAmount()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "a",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyChequeDate()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddNotDateFormatChequeDate()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "134455",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyChequeType()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyChequeMedia()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyAcquireIban()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyCarrierNationalCode()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddNonNumericCarrierNationalCode()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "a",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyCarrierNationality()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyRearImage()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyFrontImage()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyNationalityCode()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "", NationalCode = "3060035245" } },
            };
        }

        private static RequestModel AddEmptyNationalCode()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "" } },
            };
        }

        
        private static RequestModel AddNon16DigitsShahabCode()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { RealCustomer = true, NationalityCode = "IRN", NationalCode = "3060035245", ShahabCode = "12345" } },
            };
        }
        
        private static RequestModel AddEmptyAcquires()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { }
            };
        }

        private static RequestModel AddRequestWithoutRealCustomer()
        {
            return new RequestModel
            {
                SayadId = "4863000001244836",
                ChequeNumber = "388/72",
                Amount = "1000",
                ChequeDate = "1400/09/10",
                ChequeType = "Common_Cheque",
                ChequeMedia = "CHEQUE_MEDIA_PAPER",
                AcquireIban = "IR560570020201000010068001",
                CarrierNationalCode = "4900474045",
                CarrierNationality = "IRN",
                RearImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                FrontImage = "R0lGODlhAQABAAAAACH5BAEKAAEALAAAAAABAAEAAAICTAEAOw==",
                Acquires = new List<Acquire> { new Acquire { NationalityCode = "IRN", NationalCode = "3060035245" } },
            };
        }
    }
}
