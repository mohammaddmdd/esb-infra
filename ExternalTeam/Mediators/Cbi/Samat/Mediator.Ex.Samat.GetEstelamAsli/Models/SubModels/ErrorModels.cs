using System.Xml.Serialization;
using Mediator.Ex.Samat.GetEstelamAsli.Extensions;

namespace Mediator.Ex.Samat.GetEstelamAsli.Models.SubModels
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
        public PureErrorResult Error { get; set; }

        public static ErrorResult Set(ErrorResponse error)
        {
            if (error is null) return null;

            return new ErrorResult
            {
                Error = PureErrorResult.Set(error)
            };
        }
    }

    public class PureErrorResult
    {
        public string ErrorCd { get; set; }
        public string ErrorDsc { get; set; }

        public static PureErrorResult Set(ErrorResponse errorResponse)
        {
            if (errorResponse is null)
                return null;

            return new PureErrorResult()
            {
                ErrorCd = errorResponse.ErrorCd?.ToNull(),
                ErrorDsc = errorResponse.ErrorDsc?.ToNull()
            };
        }
    }
}
