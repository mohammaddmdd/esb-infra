using System;
using System.Collections.Generic;
using System.Text;
using Mediator.Ex.Safteh.DeleteRequest.Models;

namespace Test.Unit.Mediators.Cbi.Simata.DeleteRequest.Builders.RequestModelBuilder
{
    public class RequestModelBuilder
    {
        public static OutputRequest CreateSuccess(InputRequest request)
        {
            return new OutputRequest
            {
                OperationType = request.OperationType,
                RequestId = request.RequestId,
                SignedPdf = request.SignedPdf
            };
        }
    }
}
