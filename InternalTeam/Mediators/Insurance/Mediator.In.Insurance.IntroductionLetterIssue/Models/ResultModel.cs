using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;

namespace Mediator.In.Insurance.IntroductionLetterIssue.Models
{
    public class ResultModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
      
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Result ResultData { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<ErrorItem> ErrorList { get; set; }

        public static string Set(bool isSuccess, string message, int rsCode, ResponseModel responseModel = null)
        {
            return new ResultModel
            {
                IsSuccess = isSuccess,
                Message = message,
                RsCode = rsCode,
                ResultData = isSuccess? Result.Set(responseModel):null,
                ErrorList = isSuccess ? null : Result.GenerateErrorListItem(responseModel?.Validations)
            }.ToJson();
        }
    }

    public class Result
    {
        public string IntroductionLetterCode { get; set; }
        public string MedicalCenterCode { get; set; }
        public string InsuredID { get; set; }
        public string CommitmentAmount { get; set; }
        public string AcceptanceDate { get; set; }
        public string MedicalServiceCode { get; set; }
        public string WebUserAccount { get; set; }
        public string CorrectionReasonCode { get; set; }
        public string IndividualorGroup { get; set; }
        public string Description { get; set; }
        public string DoctorName { get; set; }
        public string HospitalizationDate { get; set; }
        public string SpecialtyCode { get; set; }
        public string RequestID { get; set; }
        public string Username { get; set; }
        public string InsuredFirstName { get; set; }
        public string InsuredLastName { get; set; }
        public string NationalCode { get; set; }
        public string DamageType { get; set; }
        public string Sex { get; set; }
        public string MedicalCommitment { get; set; }
        public string BirthDate { get; set; }
        public string FranchisePercent { get; set; }
        public string IntroductionLetterNumber { get; set; }
        public string ValidityDate { get; set; }

        public static Result Set(ResponseModel responseModel)
        {
            return responseModel != null ? new Result
            {
                IntroductionLetterCode = responseModel.MoarefinamehID,
                MedicalCenterCode = responseModel.Request?.MarkazPezeshkiID,
                InsuredID = responseModel.Request?.BimehShodehID,
                CommitmentAmount = responseModel.Request?.MablaghTaahod,
                AcceptanceDate = responseModel.Request?.TarikhHazineh,
                MedicalServiceCode = responseModel.Request?.KhedmatPezeshkiID,
                WebUserAccount = responseModel.Request?.KarbarWeb,
                CorrectionReasonCode = responseModel.Request?.EllatEslahID,
                IndividualorGroup = responseModel.Request?.EnferadiGoroohi,
                Description = responseModel.Request?.Sharh,
                DoctorName = responseModel.Request?.NaamPezeshk,
                HospitalizationDate = responseModel.Request?.TarikhBastari,
                SpecialtyCode = responseModel.Request?.NoeTakhasosID,
                RequestID = responseModel.Request?.RefID,
                Username = responseModel.Request?.Username,
                InsuredFirstName = responseModel.NaamBimehShodeh,
                InsuredLastName = responseModel.NaamKhanevadegiBimehShodeh,
                NationalCode = responseModel.CodeMelli,
                DamageType = responseModel.NoeKhesarat,
                Sex = responseModel.Jensiat,
                MedicalCommitment = responseModel.TaahodDarmani,
                BirthDate = responseModel.TarikhTavaload,
                FranchisePercent = responseModel.DarsadFerashiz,
                IntroductionLetterNumber = responseModel.ShomarehMoarefinameh,
                ValidityDate = responseModel.TarikhEtebar
            } : null;
        }

        public static List<ErrorItem> GenerateErrorListItem(List<Validation> validations )
        {
            if (validations == null || validations?.Count == 0) return null; 
            var errorList = new List<ErrorItem>();
            
                foreach (var validation in validations)
                errorList.Add(new ErrorItem { Code = 0, Desc = validation.Name, ParamPath = null, ParamName = null });
                return errorList;   

        }
    }
}

