using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Shared.Models
{
    [XmlRoot(ElementName = "parameter")]
	public class Parameter
	{
		[XmlAttribute(AttributeName = "key")]
		public string Key { get; set; }

		[XmlAttribute(AttributeName = "value")]
		public string Value { get; set; }

		[XmlAttribute(AttributeName = "type")]
		public string Type { get; set; }
	}

	[XmlRoot(ElementName = "request")]
	public class Request
	{
		[XmlElement(ElementName = "parameter")]
		public List<Parameter> Parameter { get; set; }

		[XmlAttribute(AttributeName = "no")]
		public string No { get; set; }
	}

	[XmlRoot(ElementName = "usecase")]
	public class Usecase
	{
		[XmlElement(ElementName = "request")]
		public Request Request { get; set; }

		[XmlAttribute(AttributeName = "name")]
		public string Name { get; set; }

		[XmlAttribute(AttributeName = "subsystem")]
		public string Subsystem { get; set; }

		[XmlAttribute(AttributeName = "pattern")]
		public string Pattern { get; set; }

		[XmlAttribute(AttributeName = "transactionId")]
		public string TransactionId { get; set; }

		[XmlElement(ElementName = "parameter")]
		public List<Parameter> Parameter { get; set; }
	}

	[XmlRoot(ElementName = "usecases")]
	public class Usecases
	{
		[XmlElement(ElementName = "usecase")]
		public Usecase Usecase { get; set; }

		[XmlAttribute(AttributeName = "username")]
		public string Username { get; set; }

		[XmlAttribute(AttributeName = "password")]
		public string Password { get; set; }

		[XmlAttribute(AttributeName = "ip")]
		public string Ip { get; set; }

		[XmlAttribute(AttributeName = "addressmode")]
		public string Addressmode { get; set; }

		[XmlAttribute(AttributeName = "basedir")]
		public string Basedir { get; set; }

		[XmlAttribute(AttributeName = "currentBranch")]
		public string CurrentBranch { get; set; }
	}

	[XmlRoot(ElementName = "list")]
	public class CoreRequestModel
	{
		[XmlElement(ElementName = "usecases")]
		public Usecases Usecases { get; set; }

		[XmlAttribute(AttributeName = "version")]
		public string Version { get; set; }
	}
}
