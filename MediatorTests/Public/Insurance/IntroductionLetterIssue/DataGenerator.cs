using Mediator.In.Insurance.IntroductionLetterIssue.Models;
using Xunit;

namespace MediatorTests.Public.Insurance.IntroductionLetterIssue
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
                   AddEmptyMedicalCenterCode(),
                   AddNonNumericMedicalCenterCode(),
                   AddEmptyInsuredID(),
                   AddNonNumericInsuredID(),
                   AddEmptyCommitmentAmount(),
                   AddNonNumericCommitmentAmount(),
                   AddEmptyAcceptanceDate(),
                   AddNotDateFormatAcceptanceDate(),
                   AddEmptyMedicalServiceCode(),
                   AddNonNumericMedicalServiceCode(),
                   AddEmptyWebUserAccount(),
                   AddNonNumericCorrectionReasonCode(),
                   AddEmptyIndividualorGroup(),
                   AddNoneNumericIndividualorGroup(),
                   AddNotDateFormatHospitalizationDate(),
                   AddNonNumericSpecialtyCode(),
                   AddEmptyRequestID(),
                   AddEmptyUsername()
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

        private static RequestModel AddEmptyMedicalCenterCode()
        {
            return new RequestModel
            {
                MedicalCenterCode = "",
                InsuredID = "70373",
                CommitmentAmount = "100000",
                AcceptanceDate="1400/01/01 22:45:33:222",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        
        private static RequestModel AddNonNumericMedicalCenterCode()
        {
            return new RequestModel
            {
                MedicalCenterCode = "a",
                InsuredID = "70373",
                CommitmentAmount = "100000",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }
        private static RequestModel AddEmptyInsuredID()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "",
                CommitmentAmount = "100000",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }
        private static RequestModel AddNonNumericInsuredID()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "a",
                CommitmentAmount = "100000",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }
        private static RequestModel AddEmptyCommitmentAmount()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddNonNumericCommitmentAmount()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "a",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }


        private static RequestModel AddEmptyAcceptanceDate()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddNotDateFormatAcceptanceDate()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "777fff",
                MedicalServiceCode = "64",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddEmptyMedicalServiceCode()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }


        private static RequestModel AddNonNumericMedicalServiceCode()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "a",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddEmptyWebUserAccount()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = "",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        
       private static RequestModel AddNonNumericCorrectionReasonCode()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                CorrectionReasonCode = "a", 
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }
        
        private static RequestModel AddEmptyIndividualorGroup()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddNoneNumericIndividualorGroup()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "a",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddNotDateFormatHospitalizationDate()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "aaaa",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddNonNumericSpecialtyCode()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                SpecialtyCode = "a",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = "majazi"
            };
        }

        private static RequestModel AddEmptyRequestID()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                SpecialtyCode = "1",
                RequestID = "",
                Username = "majazi"
            };
        }

        private static RequestModel AddEmptyUsername()
        {
            return new RequestModel
            {
                MedicalCenterCode = "1",
                InsuredID = "1",
                CommitmentAmount = "1",
                AcceptanceDate = "1400/01/01 22:45:33:222",
                MedicalServiceCode = "1",
                WebUserAccount = " \tلیلا اسدزاده - 2296225144",
                IndividualorGroup = "1",
                HospitalizationDate = "1400/01/01 22:45:33:222",
                SpecialtyCode = "1",
                RequestID = "97f0b21f-427c-5820-bfe0-35b941d371d9",
                Username = ""
            };
        }
    }
}
