using Mediator.Ex.Samat.GetEstelamRqNo.Extensions;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels
{
    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class MainErrors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<MainError> Error { get; set; }

        internal static MainErrors Create()
        {
            return new MainErrors() { Error = new List<MainError> { MainError.Create() } };
        }
    }

    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class MainError
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorCd { get; set; }

        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorDsc { get; set; }

        public static MainError Create()
        {
            return new MainError { ErrorCd = null, ErrorDsc = null };
        }
    }

    public class ErrorResult
    {
        public PureErrorResult Error { get; set; }

        public static ErrorResult Create(MainError error)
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

        public static PureErrorResult Set(MainError errorResponse)
        {
            if (errorResponse is null)
                return null;

            return new PureErrorResult()
            {
                ErrorCd = errorResponse.ErrorCd.ToNull(),
                ErrorDsc = errorResponse.ErrorDsc.ToNull()
            };
        }
    }
}