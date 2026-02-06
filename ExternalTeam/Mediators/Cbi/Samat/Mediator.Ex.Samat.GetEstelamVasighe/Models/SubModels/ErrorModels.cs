using System.Xml.Serialization;
using Mediator.Ex.Samat.GetEstelamVasighe.Extensions;

namespace Mediator.Ex.Samat.GetEstelamVasighe.Models.SubModels
{

    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class ErrorResponse
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorCd { get; set; }
        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorDsc { get; set; }
    }

    public class ErrorResult
    {
        public Error Error { get; set; }

        public static ErrorResult Set(ErrorResponse error)
        {
            if (error is null) return null;

            return new ErrorResult
            {
                Error = Error.Set(error)
            };
        }
    }

    public class Error
    {
        public string ErrorCd { get; set; }

        public string ErrorDsc { get; set; }

        public static Error Set(ErrorResponse error)
        {
            if (error is null) return null;

            return new Error
            {
                ErrorCd = error.ErrorCd?.ToNull(),
                ErrorDsc = error.ErrorDsc?.ToNull(),
            };
        }
    }
}
