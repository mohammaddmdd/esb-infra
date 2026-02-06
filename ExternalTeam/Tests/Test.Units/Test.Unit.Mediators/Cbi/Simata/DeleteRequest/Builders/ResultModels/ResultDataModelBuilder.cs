using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Ex.Safteh.DeleteRequest.Models;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.ResultModels
{
    public class ResultDataModelBuilder
    {
        public Result CreateSuccess(Response response)
        {
            return new Result
            {
                RsCode =(int) response.ResCode,
                IsSuccess=response.ResCode==1,
                Message=response.ResMessage,
            };
        }
    }
}
