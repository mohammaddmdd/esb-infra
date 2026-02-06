using Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using Test.Unit.Shared.Generators;
using Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Shared;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequestCalculator.Models
{
    public class InputRequestTest
    {
        public string OperationType { get; set; }
        public string RequestId { get; set; }
        public string SignedPdf { get; set; }
    }
    public class BankSignInputRequestTest
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }
        public BankSignResultDataTest ResultData { get; set; }
        public static BankSignInputRequestTest CreateUnsuccess()
        {
            return new BankSignInputRequestTest
            {
                IsSuccess = false,
                RsCode = RandomGenerator.IntegerMaker.Get(2, 10),
                Message = RandomGenerator.StringMaker.Get(),
                ErrorList = new List<ErrorItem>(),
                ResultData = null
            };
        }
        public static BankSignInputRequestTest CreateSuccess()
        {
            return new BankSignInputRequestTest
            {
                IsSuccess = true,
                RsCode = (int)RsCodeTypeTest.SuccessResult,
                Message = RandomGenerator.StringMaker.Get(),
                ErrorList = null,
                ResultData = new BankSignResultDataTest
                {
                    Guid = RandomGenerator.StringMaker.GetGuid(),
                    RequestId = RandomGenerator.StringMaker.Get(),
                    SignedData = RandomGenerator.StringMaker.Get(),
                }
            };
        }
    }
}
