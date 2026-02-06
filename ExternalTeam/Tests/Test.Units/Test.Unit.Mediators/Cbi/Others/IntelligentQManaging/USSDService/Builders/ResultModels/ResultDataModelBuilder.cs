using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Ex.IntelligentQManaging.USSDService.Models;

namespace Test.Unit.Mediators.Cbi.Others.IntelligentQManaging.USSDService.Builders.ResultModels
{
    public class ResultDataModelBuilder
    {
        public ResultData CreateSuccess(Response response)
        {
            return new ResultData
            {
                Branch = response.Branch,
                Date = response.Date,
                Name = response.Name,
                Number = response.Number,
                PeopleInLine = response.PeopleInLine,
                WaitingTime = response.WaitingTime
            };
        }        
    }
}
