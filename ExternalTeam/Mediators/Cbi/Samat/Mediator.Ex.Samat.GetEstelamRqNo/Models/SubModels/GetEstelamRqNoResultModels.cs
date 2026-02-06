using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.Ex.Samat.GetEstelamRqNo.Models.SubModels
{
    public class GetEstelamRqNoResultResponseMain
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public MainErrors Errors { get; set; }

        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public bool? HasError { get; set; }
    }

    [XmlRoot(ElementName = "GetEstelamRqNoResult", Namespace = "http://tempuri.org/")]
    public class GetEstelamRqNoResultOldResponse : GetEstelamRqNoResultResponseMain
    {
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public ReturnValueOldResponse ReturnValue { get; set; }
    }


    [XmlRoot(ElementName = "GetEstelamRqNoResult", Namespace = "http://tempuri.org/")]
    public class GetEstelamRqNoResultNewResponse : GetEstelamRqNoResultResponseMain
    {
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public ReturnValueNewResponse ReturnValue { get; set; }
    }
    public class GetEstelamRqNoResultOld
    {
        public MainErrors Errors { get; set; }

        public bool? HasError { get; set; }

        public OldReturnValueResult ReturnValue { get; set; }

        public static GetEstelamRqNoResultOld Create(GetEstelamRqNoResultOldResponse response = null)
        {
            if (response is null)
                return new GetEstelamRqNoResultOld
                {
                    Errors = null,
                    HasError = true,
                    ReturnValue = OldReturnValueResult.Create(new ReturnValueOldResponse { })
                };

            return new GetEstelamRqNoResultOld
            {
                Errors = response.HasError.ToSafeBool() ? response.Errors : null,
                HasError = response.HasError,
                ReturnValue = OldReturnValueResult.Create(response.ReturnValue)
            };
        }
    }
    public class GetEstelamRqNoResultNew
    {
        public MainErrors Errors { get; set; }

        public bool? HasError { get; set; }

        public ReturnValueResult ReturnValue { get; set; }

        public static GetEstelamRqNoResultNew Create(GetEstelamRqNoResultNewResponse response = null)
        {
            if (response is null)
                return new GetEstelamRqNoResultNew
                {
                    Errors = null,
                    HasError = true,
                    ReturnValue = ReturnValueResult.Create(new ReturnValueNewResponse { })
                };

            return new GetEstelamRqNoResultNew
            {
                Errors = response.HasError.ToSafeBool() ? response.Errors : null,
                HasError = response.HasError,
                ReturnValue = ReturnValueResult.Create(response.ReturnValue),
            };
        }
    }
}
