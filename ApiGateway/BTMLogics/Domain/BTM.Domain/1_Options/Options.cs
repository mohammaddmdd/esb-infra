using System;

namespace ServiceBus.ApiGateway.BTM.Domain
{
	public class Options
	{
		public string SymmetricKey { get; set; }
		public Ard Ard { get; set; } = new Ard();
		public BtmConfiguration Btm { get; set; } = new BtmConfiguration();
	}
	public class BtmConfiguration
	{
		public bool UseHttpRequestQueue { get; set; }
		public int RequestTimeout { get; set; }
		public bool AutomaticDecompression { get; set; }
		public string UseTransactionStoryRsCodeFromDate { get; set; }
		public int TransactionLockTime { get; set; }
		public bool IssueReverseByTrxCode { get; set; }
		public bool AssuranceReverseByTrxCode { get; set; }
		public bool InstallmentReverseByTrxCode { get; set; }
		public bool LoanSettlementReverseByTrxCode { get; set; }
		public int NotifCareTime { get; set; }
		public int ExistsTrxIdDelayShowResult { get; set; }
		public DateTime? TrxArchiveDateTime { get; set; }
		public DateTime? ReverseByOldVersionDateTime { get; set; }
		public int InProgressBlockElapsedSecond { get; set; } = 0;
		public bool EnableTransactionTracker { get; set; }

		public void Set(BtmConfiguration btmConfiguration)
		{
			UseHttpRequestQueue = btmConfiguration.UseHttpRequestQueue;
			RequestTimeout = btmConfiguration.RequestTimeout;
			AutomaticDecompression = btmConfiguration.AutomaticDecompression;
			UseTransactionStoryRsCodeFromDate = btmConfiguration.UseTransactionStoryRsCodeFromDate;
			TransactionLockTime = btmConfiguration.TransactionLockTime;
			IssueReverseByTrxCode = btmConfiguration.IssueReverseByTrxCode;
			AssuranceReverseByTrxCode = btmConfiguration.AssuranceReverseByTrxCode;
			InstallmentReverseByTrxCode = btmConfiguration.InstallmentReverseByTrxCode;
			LoanSettlementReverseByTrxCode = btmConfiguration.LoanSettlementReverseByTrxCode;
			NotifCareTime = btmConfiguration.NotifCareTime;
			ExistsTrxIdDelayShowResult = btmConfiguration.ExistsTrxIdDelayShowResult;
			TrxArchiveDateTime = btmConfiguration.TrxArchiveDateTime;
			ReverseByOldVersionDateTime = btmConfiguration.ReverseByOldVersionDateTime;
			InProgressBlockElapsedSecond = btmConfiguration.InProgressBlockElapsedSecond;
			EnableTransactionTracker = btmConfiguration.EnableTransactionTracker;
		}
	}

	public class Ard
	{
		public TimeSpan TransactionTimeout { get; set; }

		public void Set(Ard ard)
		{
			TransactionTimeout = ard.TransactionTimeout;
		}
	}
}