using System;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels
{
    [XmlRoot(ElementName = "GetMinimumChequeInfoByIdChequeResponse", Namespace = "http://tempuri.org/")]
    public class GetMinimumChequeInfoByIdChequeResponse
    {
        [XmlElement(ElementName = "GetMinimumChequeInfoByIdChequeResult", Namespace = "http://tempuri.org/")]
        public GetMinimumChequeInfoByIdChequeResultResponse GetMinimumChequeInfoByIdChequeResult { get; set; }
    }
}
