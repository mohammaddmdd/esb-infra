using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Sayah.AddAccountOwnerV2.CheckPersonIncapabilityByNationalCode.Models
{
    public class CheckPersonIncapabilityResponseModel
    {
        public int RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public CheckPersonIncapabilityResultDataModel ResultData { get; set; }
    }
}