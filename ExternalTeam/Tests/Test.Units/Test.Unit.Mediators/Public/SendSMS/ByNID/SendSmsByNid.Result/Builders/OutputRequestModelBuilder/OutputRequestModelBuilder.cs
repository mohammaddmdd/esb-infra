using Mediator.EX.SendSms.SendSmsByNid.Result.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Shared.Generators;

namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Builders.OutputRequestModelBuilder
{
    public class OutputRequestModelBuilder
    {

        public static SendSmsByQueueRequestTest BuildValidModel(List<string> numbers)
        {
            return new SendSmsByQueueRequestTest
            {
                MessageBody = RandomGenerator.StringMaker.Get(),
                MobileNumbers = numbers,
                SmsType = RandomGenerator.StringMaker.Get()
            };
        }
    }
}
