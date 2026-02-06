using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.IranianRanking.RegisterStandardReport.Models
{
    public class OutputRequest
    {
        /// <summary>
        ///  شماره یا شناسه ملی	
        /// </summary>
        public string NationalCode { get; set; }
        /// <summary>
        /// کد شعبه ای که از آن درخواست استعلام شده است	
        /// </summary>
        public string BranchCode { get; set; }
        /// <summary>
        /// نام کاربری شخصی که درخواست استعلام کرده است (در صورتی‌ که در سیستم شما تعریف شده است).	
        /// </summary>
        public string UserName { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                BranchCode = inputRequest.BranchCode,
                UserName = inputRequest.UserName
            };
        }
    }
}
