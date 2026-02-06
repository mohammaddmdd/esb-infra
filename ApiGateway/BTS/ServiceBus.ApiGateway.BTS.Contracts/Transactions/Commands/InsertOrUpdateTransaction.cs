using System;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands
{
	public class InsertOrUpdateTransaction
	{
		public DateTime InsertDate { get; set; } = DateTime.MinValue;
		public TransactionState State { get; set; }
		public int ModuleApiId { get; set; }
		public string TransactionId { get; set; }
		public string RequestId { get; set; }
		public int ClientId { get; set; }
		public QueueExecutorZone ExecutorZone { get; set; }
		public string TransactionKindStep { get; set; }
		public string RequestBody { get; set; }
		public int? ModuleId { get; set; }
		public string RequestUrl { get; set; }
		public string UserClaim { get; set; }
		public string RequesterNodeKey { get; set; }
		public DateTime RequesterNodeStartDateTime { get; set; }
		public bool BypassTrxDate { get; set; } = false;
		public string TrackerId { get; set; }
		public bool Reversible { get; set; } = true;
		public bool? IrReversibleByClient { get; set; }
	}
}
