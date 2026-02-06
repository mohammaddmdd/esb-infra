
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels
{
	[XmlRoot(ElementName = "GetBouncedChequesByPersonInfoResponse", Namespace = "http://tempuri.org/")]
	public class GetBouncedChequesByPersonInfoResponse
	{
		[XmlElement(ElementName = "GetBouncedChequesByPersonInfoResult", Namespace = "http://tempuri.org/")]
		public GetBouncedChequesByPersonInfoResult GetBouncedChequesByPersonInfoResult { get; set; }
	}
}
