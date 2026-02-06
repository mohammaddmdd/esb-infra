using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.SearchLoanIB3.Models
{
    public class ResultDataModel
    {
        public List<Result> Result { get; set; }
        public static ResultDataModel Create(ResponseModel resultData)
        {
            return resultData == null ? null : new ResultDataModel
            {
                Result = resultData.SearchLoanFileVO.Select(x => new Result
                {
                    Number = x.Number,
                    ApprovedAmount = x.ApprovedAmount,
                    CustomerName = x.CustomerName,
                    IsPayed = x.IsPayed,
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string Number { get; set; }
        public string ApprovedAmount { get; set; }
        public string CustomerName { get; set; }
        public string IsPayed { get; set; }
    }
}