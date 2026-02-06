using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mediator.In.Core.SearchGuaranteedLoanFile.Models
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
                    Status = x.FileStatus,
                    GrantDate = x.GrantDate,
                    Title = x.Title
                }).ToList()
            };
        }
    }
    public class Result
    {
        public string Number { get; set; }
        public string ApprovedAmount { get; set; }
        public string CustomerName { get; set; }
        public string Status { get; set; }
        public string Title { get; set; }
        public string GrantDate { get; set; }

    }
}