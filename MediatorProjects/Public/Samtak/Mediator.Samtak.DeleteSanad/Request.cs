using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Mediator.Samtak.DeleteSanad
{
    public class Request
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(NonEmptyStringConverter))]
        //[Description("کد بانک")]
        public string BankShobehCode { get; set; }
        public string ShomarehAbzar { get; set; }
        public string ShomarehRadifSanad { get; set; }
        public List<NahveyePardakht> NahveyePardakhtList { get; set; }

    }

    public class NahveyePardakht
    {
        public string Mablagh { get; set; }
        public string MahalTaminArz { get; set; }
        public string ModatBeMah { get; set; }
        public string PardakhtTypeCode { get; set; }
    }

}
