using System.Collections.Generic;

namespace Mediator.Hamyari.CreateRealCustomer
{
    class ResponseModel
    {
        public int ErrorCode { get; set; }
        public string Message { get; set; }
        public long RequestVersion { get; set; }
        public string SerialNumber { get; set; }
        public Dictionary<string, string[]> ModelStateErrors { get; set; }
    }
}
