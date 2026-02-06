using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;


namespace Test.Unit.Mediators.Core.Cheque.SendDigitalChequeBookRequest.Models
{
    public class ResponseModelSSO
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public ResultDataModel ResultData { get; set; }
    }
    public class ResultDataModel
    {
        public UserIdentifierModel UserIdentifier { get; set; }
        public string MsspTransId { get; set; }
        public StatusModel Status { get; set; }
        public string Signature { get; set; }
    }
    public class UserIdentifierModel
    {
        public string Owner { get; set; }
        public string Holder { get; set; }
        public string CertificateProfileTypeId { get; set; }
        public string CertificateAlias { get; set; }
    }
    public class StatusModel
    {
        public StatusCodeModel StatusCode { get; set; }
        public string StatusMessage { get; set; }
        public string StatusDetail { get; set; }
    }
    public class StatusCodeModel
    {
        public string Value { get; set; }
    }
}