using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Cbi.Samat.SendTashilatGroup.Models
{
    public class ResultSuccessTest
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

        public static ResultSuccessTest Set()
        {            
            return new ResultSuccessTest()
            {
                IsSuccess = true,
                Message = RsCodeResource.SuccessResult,
                RsCode = RsCodeResource.SuccessResult.ToSafeInt(),
                ErrorList = null
            };
        }
    }
}
