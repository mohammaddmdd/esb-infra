using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Models
{
    public class InputRequest
    {
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(10:10)=>1114;")]
        public string Nin { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ShenasnameSeri { get; set; }

        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:6)=>1114;")]
        public string ShenasnameSerial { get; set; }

        public string Name { get; set; }

        public string Family { get; set; }

        public string FatherName { get; set; }

        public string ShenasnameNo { get; set; }

        public string BirthDate { get; set; }

        public string ShenasnameIssueDate { get; set; }

        public string Gender { get; set; }

        public string CardSeriSerial { get; set; }

        public string OfficeCode { get; set; }

        //internal void Validate()
        //{
        //    var errors = new List<ErrorItem>();                     

        //    if (Nin.Contains('-') || Nin.Contains(' '))
        //        errors.Add(new ErrorItem() { Code = (int)RsCodeType.WrongInputParameters, ParamName = nameof(Nin), ParamPath = nameof(Nin) });

        //    if (errors.Any())
        //        throw new MediatorException("InvalidInputRequest", (int)RsCodeType.WrongInputParameters, errors);
        //}
    }
}
