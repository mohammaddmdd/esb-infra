using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Core.GetBankCertInfo.SabteAsnad.Order.Models
{
    public class Result
    {
        public string certID { get; set; }
        public string accessno { get; set; }
        public int? bankID { get; set; }
        public string bankName { get; set; }
        public int? branchCode { get; set; }
        public string branchName { get; set; }
        public string amount { get; set; }
        public string persianDate { get; set; }
        public string company { get; set; }
        public string account { get; set; }
        public string shebaID { get; set; }
        public int respCode { get; set; }
        public string message { get; set; }


        internal static Result Create(MediatorException exception)
        {
            return new Result
            {
                respCode = exception.RsCode,
                message = exception.Message,
                accessno = null,
                account = null,
                amount = null,
                bankID = null,
                bankName = null,
                branchCode = null,
                branchName = null,
                certID = null,
                company = null,
                persianDate = null,
                shebaID = null
            };
        }
        internal static Result Create(string message, int rsCode)
        {
            return new Result
            {
                respCode = rsCode,
                message = message,
                accessno = null,
                account = null,
                amount = null,
                bankID = null,
                bankName = null,
                branchCode = null,
                branchName = null,
                certID = null,
                company = null,
                persianDate = null,
                shebaID = null
            };
        }
    }
}
