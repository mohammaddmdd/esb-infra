using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.ResponseModels
{
    public class ResponseTest
    {
        public int resultCode { get; set; }
    }

    public interface IResponse
    {
    }

    public class FailedResponseTest : IResponse
    {
        public string errorMessage { get; set; }

        public string errorCode { get; set; }
    }

    public class FailedValidationResponseTest : IResponse
    {
        public Dictionary<string, string> errorMessage { get; set; }

        public string errorCode { get; set; }
    }
}
