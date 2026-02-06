using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Models;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Models.SubModels;
using Test.Unit.Mediators.Cbi.Rate.GetRates.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Rate.GetRates.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public ResponseTest InvalidCredentialFailedResponse { get; set; }
        public ResponseTest InvalidRequestFailedResponse { get; set; }
        public ResponseTest InvalidPersianDateFailedResponse { get; set; }
        public ResponseTest InvalidDateFailedResponse { get; set; }
        public ResponseTest SuccessResponse { get; set; }
        public ResponseTest NullRatesSuccessResponse { get; set; }

        public ResponseModelBuilder()
        {
            SuccessResponse = BuildSuccessResponseModel();
            NullRatesSuccessResponse = BuildNullRatesSuccessResponseModel();
            InvalidCredentialFailedResponse = BuildFailedResponseModel(GetRatesTestConst.InvalidCredentialError);
            InvalidRequestFailedResponse = BuildFailedResponseModel(GetRatesTestConst.InvalidRequestError);
            InvalidPersianDateFailedResponse = BuildFailedResponseModel(GetRatesTestConst.InvalidPersianDateError);
            InvalidDateFailedResponse = BuildFailedResponseModel(GetRatesTestConst.InvalidDateError);
        }

        private ResponseTest BuildSuccessResponseModel()
        {
            return new ResponseTest
            {
                IsOK = true,
                Rates = BuildRates(),
                Error = null,
                ErrorMsg = null
            };
        }
        private ResponseTest BuildNullRatesSuccessResponseModel()
        {
            return new ResponseTest
            {
                IsOK = true,
                Rates = null,
                Error = null,
                ErrorMsg = null
            };
        }
        private ResponseTest BuildFailedResponseModel(string error)
        {
            return new ResponseTest
            {
                IsOK = false,
                Rates = null,
                Error = error,
                ErrorMsg = RandomGenerator.StringMaker.Get()
            };
        }
        private List<ResponseCurrencyRateDTOTest> BuildRates()
        {
            return new List<ResponseCurrencyRateDTOTest> {
                ResponseCurrencyRateDTOTest.Create(),
                ResponseCurrencyRateDTOTest.Create()
            };
        }
    }
}
