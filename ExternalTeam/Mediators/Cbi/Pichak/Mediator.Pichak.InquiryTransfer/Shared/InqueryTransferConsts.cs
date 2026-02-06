using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Pichak.InquiryTransfer.Shared
{
    public class InqueryTransferConsts
    {
        public const string JsonContentType = "application/json";
        public const string SignHeaderPayload = "PichakSignHeaderPayload";
        public const string Certificate = "PichakCertificate";
        public const string JwsSignature = "x-jws-signature";
        public const string Username = "PichakUserName";
        public const string Password = "PichakPassword";
        public const string Authorization = "Authorization";
        public const string RequestTraceId = "requestTraceId";
        public const string SourceName = "Pichak";
    }
}
