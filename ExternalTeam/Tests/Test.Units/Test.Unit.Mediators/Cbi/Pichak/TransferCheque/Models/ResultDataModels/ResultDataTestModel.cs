using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.ResponseModels;

namespace Test.Unit.Mediators.Cbi.Pichak.TransferCheque.Models.ResultDataModels
{
    public class ResultDataTest
    {
        public string RequestTraceId { get; set; }
        public int? ResultCode { get; set; }

        public static ResultDataTest Set(string requestTraceId, ResponseTest pichakResponse)
        {
            if (pichakResponse == null)
                return null;

            return new ResultDataTest
            {
                RequestTraceId = requestTraceId,
                ResultCode = pichakResponse.resultCode
            };
        }

        public static ResultDataTest Set(string requestTraceId)
        {
            if (string.IsNullOrWhiteSpace(requestTraceId))
                return null;

            return new ResultDataTest
            {
                RequestTraceId = requestTraceId
            };
        }
    }
}
