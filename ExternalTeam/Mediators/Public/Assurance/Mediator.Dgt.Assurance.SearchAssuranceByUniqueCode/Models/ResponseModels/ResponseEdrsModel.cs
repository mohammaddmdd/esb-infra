using System.ComponentModel;
using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
	[XmlRoot(ElementName = "Edrs", Namespace = "http://schemas.datacontract.org/2004/07/")]
	public class Edrs
	{
		[Description("کد استاندارد نوع گروه بندی")]
		[XmlElement(ElementName = "CarGrpCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string CarGrpCod { get; set; }

		[Description("کشور سازنده خودرو")]
		[XmlElement(ElementName = "CntryCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string CntryCod { get; set; }

		[Description("تعداد سال عدم خسارت رشته بدنه")]
		[XmlElement(ElementName = "DisBdnYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string DisBdnYrNum { get; set; }

		[Description("تعداد سال عدم خسارت مالی - بیمه نامه صادره")]
		[XmlElement(ElementName = "DisFnYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string DisFnYrNum { get; set; }

		[Description("درصد تخفیفات خسارت مالی")]
		[XmlElement(ElementName = "DisFnYrPrcnt", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string DisFnYrPrcnt { get; set; }

		[Description("تعداد سال عدم خسارت جانی - بیمه نامه صادره")]
		[XmlElement(ElementName = "DisLfYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string DisLfYrNum { get; set; }

		[Description("درصد تخفیفات خسارت جانی")]
		[XmlElement(ElementName = "DisLfYrPrcnt", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string DisLfYrPrcnt { get; set; }

		[Description("تعداد سال عدم خسارت حوادث راننده - بیمه نامه صادره")]
		[XmlElement(ElementName = "DisPrsnYrNum", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string DisPrsnYrNum { get; set; }

		[Description("درصد تخفیفات خسارت راننده")]
		[XmlElement(ElementName = "DisPrsnYrPrcnt", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string DisPrsnYrPrcnt { get; set; }

		[Description("شماره الحاقیه")]
		[XmlElement(ElementName = "EdrsCmpDocNo", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string EdrsCmpDocNo { get; set; }

		[Description("نوع الحاقیه")]
		[XmlElement(ElementName = "EdrsTyp", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string EdrsTyp { get; set; }

		[Description("شماره موتور خودرو")]
		[XmlElement(ElementName = "Mtrnum", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string Mtrnum { get; set; }

		[Description("شماره پلاک خودرو")]
		[XmlElement(ElementName = "Plk", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string Plk { get; set; }

		[Description("شماره شاسی خودرو")]
		[XmlElement(ElementName = "ShsNam", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string ShsNam { get; set; }

		[Description("کد استاندارد نوع کاربری")]
		[XmlElement(ElementName = "UsgCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string UsgCod { get; set; }

		[Description("شماره VIN خودرو")]
		[XmlElement(ElementName = "VIN", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string VIN { get; set; }

		[Description("کد استاندارد نوع خودرو")]
		[XmlElement(ElementName = "VehSysCod", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public string VehSysCod { get; set; }
	}
}
