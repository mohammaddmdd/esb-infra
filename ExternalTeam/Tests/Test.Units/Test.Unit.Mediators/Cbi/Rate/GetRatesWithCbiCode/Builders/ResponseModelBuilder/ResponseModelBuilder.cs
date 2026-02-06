using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models.SubModels;
using Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Shared;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Builders.ResponseModelBuilder
{
    public class ResponseModelBuilder
    {
        public ResponseTest InvalidCredentialFailedResponse { get; set; }
        public ResponseTest InvalidRequestFailedResponse { get; set; }
        public ResponseTest InvalidCurrencyCodeFailedResponse { get; set; }
        public ResponseTest InvalidDateFailedResponse { get; set; }
        public ResponseTest RateIsntExistFailedResponse { get; set; }
        public ResponseTest SuccessResponse { get; set; }
        public ResponseTest NullRatesSuccessResponse { get; set; }

        public ResponseModelBuilder()
        {
            SuccessResponse = BuildSuccessResponseModel();
            NullRatesSuccessResponse = BuildNullRatesSuccessResponseModel();
            InvalidCredentialFailedResponse = BuildFailedResponseModel(GetRatesWithCbiCodeTestConst.InvalidCredentialError);
            InvalidRequestFailedResponse = BuildFailedResponseModel(GetRatesWithCbiCodeTestConst.InvalidRequestError);
            InvalidCurrencyCodeFailedResponse = BuildFailedResponseModel(GetRatesWithCbiCodeTestConst.InvalidCurrencyCodeError);
            InvalidDateFailedResponse = BuildFailedResponseModel(GetRatesWithCbiCodeTestConst.InvalidDateError);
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
        private List<ResponseNewCurrencyRateDTOTest> BuildRates()
        {
            return new List<ResponseNewCurrencyRateDTOTest> {
                ResponseNewCurrencyRateDTOTest.Create(),
                ResponseNewCurrencyRateDTOTest.Create()
            };
        }
    }
}
