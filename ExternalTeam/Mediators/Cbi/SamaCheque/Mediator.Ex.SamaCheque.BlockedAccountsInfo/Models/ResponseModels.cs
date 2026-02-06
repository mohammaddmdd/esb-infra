using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models
{

	[XmlRoot(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class ErrorList
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public List<Error> Errors { get; set; }
	}


	[XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class Error
	{
		[XmlElement(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string ErrorCode { get; set; }
		[XmlElement(ElementName = "Field", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string Field { get; set; }
	}

	[XmlRoot(ElementName = "HokmByIdCheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
	public class HokmByIdCheque
	{
		[XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public long? Amount { get; set; }
		[XmlElement(ElementName = "BankName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string BankName { get; set; }
		[XmlElement(ElementName = "Bankcode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public long? Bankcode { get; set; }
		[XmlElement(ElementName = "HokmId", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public long? HokmId { get; set; }
		[XmlElement(ElementName = "HokmIdFormat", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string HokmIdFormat { get; set; }
		[XmlElement(ElementName = "HokmStatus", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string HokmStatus { get; set; }
		[XmlElement(ElementName = "HokmStatusName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string HokmStatusName { get; set; }
		[XmlElement(ElementName = "IdCheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public long? IdCheque { get; set; }
		[XmlElement(ElementName = "LastModifyDateTimeShamsi", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string LastModifyDateTimeShamsi { get; set; }
		[XmlElement(ElementName = "MaskedIBAN", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string MaskedIBAN { get; set; }
		[XmlElement(ElementName = "NationalId", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public long? NationalId { get; set; }
		[XmlElement(ElementName = "PersonType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public long? PersonType { get; set; }
		[XmlElement(ElementName = "PersonTypeName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string PersonTypeName { get; set; }
		[XmlElement(ElementName = "RequestBlockingDateShamsi", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string RequestBlockingDateShamsi { get; set; }
		[XmlElement(ElementName = "RequestUnblockingDateShamsi", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public string RequestUnblockingDateShamsi { get; set; }
		[XmlElement(ElementName = "WorkId", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public long? WorkId { get; set; }
	}

	[XmlRoot(ElementName = "BlockedAccounts", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class BlockedAccounts
	{
		[XmlElement(ElementName = "HokmByIdCheque", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.BlockingSystem.Report.Models")]
		public List<HokmByIdCheque> HokmByIdCheque { get; set; }
	}

	[XmlRoot(ElementName = "GetBlockedAccountsByIdChequeResult", Namespace = "http://tempuri.org/")]
	public class GetBlockedAccountsByIdChequeResult
	{
		[XmlElement(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public ErrorList ErrorList { get; set; }

		[XmlElement(ElementName = "IsValid", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public bool? IsValid { get; set; }

		[XmlElement(ElementName = "RequestDateTime", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public DateTime? RequestDateTime { get; set; }

		[XmlElement(ElementName = "RequestInfo", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string RequestInfo { get; set; }

		[XmlElement(ElementName = "BlockedAccounts", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public BlockedAccounts BlockedAccounts { get; set; }

		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public bool? ReturnValue { get; set; }
	}

	[XmlRoot(ElementName = "GetBlockedAccountsByIdChequeResponse", Namespace = "http://tempuri.org/")]
	public class GetBlockedAccountsByIdChequeResponse
	{
		[XmlElement(ElementName = "GetBlockedAccountsByIdChequeResult", Namespace = "http://tempuri.org/")]
		public GetBlockedAccountsByIdChequeResult GetBlockedAccountsByIdChequeResult { get; set; }
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "GetBlockedAccountsByIdChequeResponse", Namespace = "http://tempuri.org/")]
		public GetBlockedAccountsByIdChequeResponse GetBlockedAccountsByIdChequeResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }
	}
}
