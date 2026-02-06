using System;
using System.Collections.Generic;
using System.Text;
using Test.Unit.Infrastructure;
using Test.Unit.Shared.Resources;

namespace Test.Unit.Mediators.Internal.Pod.GetPublicKeyIssuer.Models
{
    public class ExpectedResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }

        internal static ExpectedResult Create()
        {
            return new ExpectedResult
            {
                IsSuccess = false,
                Message = "کاربر مورد نظر یافت نشد .",
                RsCode = RsCodeResource.OcpNullCustomer.ToSafeInt()
            };
        }
    }
}
