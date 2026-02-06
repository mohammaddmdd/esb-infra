using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.In.Pichak.InquiryTransferCheque.Start.Models
{
    internal class OutputRequestModel
    {
        public static byte[] CreateSecondaryBodyBytes(InputRequestModel inputRequestModel)
        {
            return new SearchRealCustomerByNationalCodeRequestModel
            {
                NationalCode = inputRequestModel.HolderIdCode
            }.ToSafeJson().ConvertToBytes();
        }
    }
}
