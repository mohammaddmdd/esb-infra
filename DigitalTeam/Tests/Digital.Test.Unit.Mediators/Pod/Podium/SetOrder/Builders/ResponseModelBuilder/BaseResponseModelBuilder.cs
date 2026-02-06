using Digital.Test.Unit.Shared.Generators;
using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Dgt.Pod.Podium.SetOrder.Models;
using Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels;
using Digital.Test.Unit.Infrastructure;

namespace Digital.Test.Unit.Mediators.Pod.Podium.SetOrder.Builders.ResponseModelBuilder
{
    public abstract class BaseResponseModelBuilder
    {
        public static Response ValidModel { get; }

        public static ResponseInnerResult ValidInnerResultModel { get; }

        static BaseResponseModelBuilder()
        {
            ValidInnerResultModel = BuildValidInnerResult();
            ValidModel = BuildValidModel(ValidInnerResultModel);
        }

        private static Response BuildValidModel(ResponseInnerResult responseInnerResult)
        {
            return new Response()
            {
                ErrorCode = "0",
                HasError = false,
                Result = new ResponseResult() { Result = responseInnerResult?.ToJson() },
                Count = RandomGenerator.IntegerMaker.Get(0, 0),
                MessageId = RandomGenerator.LongMaker.Get(),
                Message = RandomGenerator.StringMaker.Get(),
                Ott = RandomGenerator.StringMaker.Get(),
                ReferenceNumber = RandomGenerator.StringMaker.GetNumeric(10),
                StatusCode = RandomGenerator.StringMaker.Get()
            };
        }

        private static ResponseInnerResult BuildValidInnerResult()
        {
            return new ResponseInnerResult()
            {
                OrderId = RandomGenerator.StringMaker.Get()
            };
        }
     
    }
}
