using System.Xml.Serialization;

namespace Mediator.Ex.Sinap.InwayInfo.Models.SubModels
{
    [XmlRoot(ElementName = "InwayItem", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
	public class InwayItemResponse
	{
		[XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
		public long? Amount { get; set; }
		[XmlElement(ElementName = "MoneyStatus", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
		public string MoneyStatus { get; set; }
		[XmlElement(ElementName = "MoneyUnit", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
		public string MoneyUnit { get; set; }
		[XmlElement(ElementName = "Packet", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
		public long? Packet { get; set; }
		[XmlElement(ElementName = "Piece", Namespace = "http://schemas.datacontract.org/2004/07/SinapProject.Model")]
		public long? Piece { get; set; }
	}

	public class InwayItemResult
	{
		public long? Amount { get; set; }
		public string MoneyStatus { get; set; }
		public string MoneyUnit { get; set; }
		public long? Packet { get; set; }
		public long? Piece { get; set; }

		public static InwayItemResult Set(InwayItemResponse response)
		{
			if (response is null)
				return null;

			return new InwayItemResult
			{
				Amount = response.Amount,
				MoneyStatus = response.MoneyStatus,
				MoneyUnit = response.MoneyUnit ,
				Packet = response.Packet , 
				Piece = response.Piece
			};
		}
	}
}
