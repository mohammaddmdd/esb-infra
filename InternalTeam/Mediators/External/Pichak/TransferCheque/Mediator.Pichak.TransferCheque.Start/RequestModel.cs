using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Pichak.TransferCheque.Start
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string Holder { get; set; }

        [JsonConverter(typeof(ValidateLengthRange), 0, 3)]
        [JsonProperty(Required = Required.Always)]
        public string BankCode { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public List<Receiver> Receivers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Signers> Signers { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(1:16)")]
        public string SayadId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AcceptTransfer { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(1:250)")]
        [JsonProperty(Required = Required.Always)]
        public string Description { get; set; }

        public string ToIban { get; set; }

        public string Reason { get; set; }
        public int? GiveBack { get; set; }

        public bool IsBadRequest(RequestModel model)
        {
            return
                  !Enum.IsDefined(typeof(BooleanType), model.AcceptTransfer) ||
                   (!string.IsNullOrEmpty(model.ToIban) && model.ToIban.Length != 26) ||
                   model.Signers.Any(x =>
                                   !Enum.IsDefined(typeof(BooleanType), x.LegalStamp) ||
                                   (x.Signer.IdType != "1" && x.Signer.IdType != "3") ||
                                   (x.Signer.IdType == "1" && x.Signer.IdCode.Length != 10) ||
                                   (x.Signer.IdType == "3" && x.Signer.IdCode.Length > 16)) ||
                  (model.Receivers != null && model.Receivers.Any(x =>
                                        (!string.IsNullOrEmpty(x.ShahabId) && x.ShahabId.Length != 16) ||
                                        !Enum.IsDefined(typeof(IdType), Convert.ToInt32(x.IdType)) ||
                                        (x.IdType == "1" && x.IdCode.Length != 10) ||
                                        (x.IdType == "2" && x.IdCode.Length != 11) ||
                                        ((x.IdType == "3" || x.IdType == "4") && x.IdCode.Length > 16))) ||
                                       (model.GiveBack.HasValue && model.GiveBack != 1 && model.GiveBack != 0) ||
                  (model.GiveBack.HasValue && model.GiveBack == 1 && (Receivers != null || ToIban != null || Reason != null)) ||
                  (((model.GiveBack.HasValue && model.GiveBack == 0) || (model.GiveBack == null)) && (Receivers == null || !Receivers.Any()));
        }

    }

    public class Receiver
    {
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(1:250)")]
        [JsonProperty(Required = Required.Always)]
        public string Name { get; set; }

        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string IdCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(:1)")]
        [JsonProperty(Required = Required.Always)]
        public string IdType { get; set; }

    }
    public class Signers
    {

        [JsonProperty(Required = Required.Always)]
        public int LegalStamp { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Signer Signer { get; set; }

    }
    public class Signer
    {
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(1:250)")]
        [JsonProperty(Required = Required.Always)]
        public string Name { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(:16)")]
        [JsonProperty(Required = Required.Always)]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string IdCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;Length(:1)")]
        [JsonProperty(Required = Required.Always)]
        public string IdType { get; set; }

    }
    enum IdType
    {
        Real = 1,
        Legal,
        ForeignReal,
        ForeignLegal
    }

    enum BooleanType
    {
        False,
        True
    }
}