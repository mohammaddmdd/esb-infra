using System.Xml.Serialization;
using Mediator.Ex.Samat.GetEstelamZamen.Extensions;

namespace Mediator.Ex.Samat.GetEstelamZamen.Models.SubModels
{
	[XmlRoot(ElementName = "EstelamZamenRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class EstelamZamenRowResponse
	{
		[XmlElement(ElementName = "AmBedehiKol", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmBedehiKol { get; set; }
		[XmlElement(ElementName = "AmBenefit", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmBenefit { get; set; }
		[XmlElement(ElementName = "AmDirkard", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmDirkard { get; set; }
		[XmlElement(ElementName = "AmEltezam", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmEltezam { get; set; }
		[XmlElement(ElementName = "AmMashkuk", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmMashkuk { get; set; }
		[XmlElement(ElementName = "AmMoavagh", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmMoavagh { get; set; }
		[XmlElement(ElementName = "AmOriginal", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmOriginal { get; set; }
		[XmlElement(ElementName = "AmSarResid", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmSarResid { get; set; }
		[XmlElement(ElementName = "AmSukht", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmSukht { get; set; }
		[XmlElement(ElementName = "AmTahod", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string AmTahod { get; set; }
		[XmlElement(ElementName = "BankCode", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string BankCode { get; set; }
		[XmlElement(ElementName = "Date", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string Date { get; set; }
		[XmlElement(ElementName = "DateSarResid", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string DateSarResid { get; set; }
		[XmlElement(ElementName = "PrcntZemanat", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string PrcntZemanat { get; set; }
		[XmlElement(ElementName = "RequestNum", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string RequestNum { get; set; }
		[XmlElement(ElementName = "RequstType", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string RequstType { get; set; }
		[XmlElement(ElementName = "ShobeCode", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ShobeCode { get; set; }
		[XmlElement(ElementName = "ShobeName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ShobeName { get; set; }
		[XmlElement(ElementName = "ZmntIdNo", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ZmntIdNo { get; set; }
		[XmlElement(ElementName = "ZmntLName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ZmntLName { get; set; }
		[XmlElement(ElementName = "ZmntLgId", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ZmntLgId { get; set; }
		[XmlElement(ElementName = "ZmntName", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ZmntName { get; set; }
	}

	public class EsbEstelamZamenRowResult
	{
		public string AmBedehiKol { get; set; }
		public string AmBenefit { get; set; }
		public string AmDirkard { get; set; }
		public string AmEltezam { get; set; }
		public string AmMashkuk { get; set; }
		public string AmMoavagh { get; set; }
		public string AmOriginal { get; set; }
		public string AmSarResid { get; set; }
		public string AmSukht { get; set; }
		public string AmTahod { get; set; }
		public string BankCode { get; set; }
		public string Date { get; set; }
		public string DateSarResid { get; set; }
		public string PrcntZemanat { get; set; }
		public string RequestNum { get; set; }
		public string RequstType { get; set; }
		public string ShobeCode { get; set; }
		public string ShobeName { get; set; }
		public string ZmntIdNo { get; set; }
		public string ZmntLName { get; set; }
		public string ZmntLgId { get; set; }
		public string ZmntName { get; set; }

		public static EsbEstelamZamenRowResult Set(EstelamZamenRowResponse response)
		{
			if (response is null) return null;

			return new EsbEstelamZamenRowResult()
			{
				AmBedehiKol = response.AmBedehiKol?.ToNull(),
				AmBenefit = response.AmBenefit?.ToNull(),
				AmDirkard = response.AmDirkard?.ToNull(),
				AmEltezam = response.AmEltezam?.ToNull(),
				AmMashkuk = response.AmMashkuk?.ToNull(),
				AmMoavagh = response.AmMoavagh?.ToNull(),
				AmOriginal = response.AmOriginal?.ToNull(),
				AmSarResid = response.AmSarResid?.ToNull(),
				AmSukht = response.AmSukht?.ToNull(),
				AmTahod = response.AmTahod?.ToNull(),
				BankCode = response.BankCode?.ToNull(),
				Date = response.Date?.ToNull(),
				DateSarResid = response.DateSarResid?.ToNull(),
				PrcntZemanat = response.PrcntZemanat?.ToNull(),
				RequestNum = response.RequestNum?.ToNull(),
				RequstType = response.RequstType?.ToNull(),
				ShobeName = response.ShobeName?.ToNull(),
				ShobeCode = response.ShobeCode?.ToNull(),
				ZmntIdNo = response.ZmntIdNo?.ToNull(),
				ZmntLgId = response.ZmntLgId?.ToNull(),
				ZmntLName = response.ZmntLName?.ToNull(),
				ZmntName = response.ZmntName?.ToNull(),
			};
		}
	}

	public class PureEstelamZamenRowResult
	{
		public string AmBedehiKol { get; set; }
		public string AmBenefit { get; set; }
		public string AmDirkard { get; set; }
		public string AmEltezam { get; set; }
		public string AmMashkuk { get; set; }
		public string AmMoavagh { get; set; }
		public string AmOriginal { get; set; }
		public string AmSarResid { get; set; }
		public string AmSukht { get; set; }
		public string AmTahod { get; set; }
		public string BankCode { get; set; }
		public string Date { get; set; }
		public string DateSarResid { get; set; }
		public string PrcntZemanat { get; set; }
		public string RequestNum { get; set; }
		public string RequstType { get; set; }
		public string ShobeCode { get; set; }
		public string ShobeName { get; set; }
		public string ZmntIdNo { get; set; }
		public string ZmntLName { get; set; }
		public string ZmntLgId { get; set; }
		public string ZmntName { get; set; }

		public static PureEstelamZamenRowResult Set(EstelamZamenRowResponse response)
		{
			if (response is null) return null;

			return new PureEstelamZamenRowResult()
			{
				AmBedehiKol = response.AmBedehiKol?.ToNull(),
				AmBenefit = response.AmBenefit?.ToNull(),
				AmDirkard = response.AmDirkard?.ToNull(),
				AmEltezam = response.AmEltezam?.ToNull(),
				AmMashkuk = response.AmMashkuk?.ToNull(),
				AmMoavagh = response.AmMoavagh?.ToNull(),
				AmOriginal = response.AmOriginal?.ToNull(),
				AmSarResid = response.AmSarResid?.ToNull(),
				AmSukht = response.AmSukht?.ToNull(),
				AmTahod = response.AmTahod?.ToNull(),
				BankCode = response.BankCode?.ToNull(),
				Date = response.Date?.ToNull(),
				DateSarResid = response.DateSarResid?.ToNull(),
				PrcntZemanat = response.PrcntZemanat?.ToNull(),
				RequestNum = response.RequestNum?.ToNull(),
				RequstType = response.RequstType?.ToNull(),
				ShobeName = response.ShobeName?.ToNull(),
				ShobeCode = response.ShobeCode?.ToNull(),
				ZmntIdNo = response.ZmntIdNo?.ToNull(),
				ZmntLgId = response.ZmntLgId?.ToNull(),
				ZmntLName = response.ZmntLName?.ToNull(),
				ZmntName = response.ZmntName?.ToNull(),			
			};
		}
	}
}
