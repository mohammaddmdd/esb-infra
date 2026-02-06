using System;
using System.Security.AccessControl;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.GlobalModel;

namespace ServiceBus.ApiGateway.Core.Business.TransactionModels
{
	public interface ITransactionObject { }
	public interface ITransaction<out T> { }

	public class BaseTransaction : IMediatorBaseTransaction
	{
		public string TransactionId { get; set; }
		public string RequestId { get; set; }
		public int ClientId { get; set; }
		public bool BypassTrxDate { get; set; } = false;
	}

	public class Transaction : BaseTransaction, IMediatorTransaction
	{
		public ITransactionObject TransactionObject { get; set; }
		public int Index { get; set; }
		public int DataKind { get; set; }
		public string DataKindName { get; set; }
		public QueueExecutorZone RequestZone { get; set; }
		public int RsCode { get; set; }
		public DateTime CreateDateTime { get; set; } = DateTime.MinValue;
		public bool SkipFailedReverse { get; set; }
		public bool Irreversible { get; set; }
		public int PaymentTimeout { get; set; }
		public string ExtraData { get; set; }
		public bool IsAllSubTrxSuccess { get; set; }
		public int? State { get; set; }
		public string SenderNodeKey { get; set; }
	}

	public class RedisContradictionTransaction : BaseTransaction
	{
		public object TransactionObject { get; set; }
		public int Index { get; set; }
		public int DataKind { get; set; }
		public string DataKindName { get; set; }
		public QueueExecutorZone RequestZone { get; set; }
		public int RsCode { get; set; }
		public DateTime CreateDateTime { get; set; } = DateTime.MinValue;
		public bool SkipFailedReverse { get; set; }
		public bool Irreversible { get; set; }
		public int PaymentTimeout { get; set; }
		public string ExtraData { get; set; }
		public bool IsAllSubTrxSuccess { get; set; }
		public int? State { get; set; }
		public string SenderNodeKey { get; set; }
	}

	public class TransactionInputJsonModel
	{
		public string TransactionId { get; set; }
		public string UID { get; set; }
	}

	public class GetTranasctionModel
	{
		public GetTranasctionModel()
		{
			Response = new TransactionSmallViewModel();
		}
		public string TransactionId { get; set; }
		private string requestTransactionId;
		public string RequestTransactionId
		{
			get
			{
				if (string.IsNullOrWhiteSpace(requestTransactionId))
					return TransactionId;
				else
					return requestTransactionId;
			}
			set
			{
				requestTransactionId = value;
			}
		}
		public bool IsSuccess { get; set; }
		public int RsCode { get; set; }
		public TransactionSmallViewModel Response { get; set; }
		public int HttpStatusCode { get; set; }
		public string UserClaim { get; set; }
	}

	public class GetExistsTranasctionModel : GetTranasctionModel
	{
		public bool IsExists { get; set; }
	}

	[Serializable]
	public class Transaction<T> : Transaction, ITransaction<T> where T : ITransactionObject, new()
	{
		public Transaction(string transactionId, int clientId, T transactionObject, TransactionKind tranKind)
		{
			TransactionId = transactionId;
			ClientId = clientId;
			TransactionObject = transactionObject;
			DataKind = (int)tranKind;
			DataKindName = tranKind.ToString();
		}
	}

	public class TransactionSmallInsertOrUpdateModel : BaseTransaction
	{
		public DateTime InsertDate { get; set; } = DateTime.MinValue;
		public TransactionState State { get; set; }
		public int ModuleApiId { get; set; }
		public QueueExecutorZone ExecutorZone { get; set; }
		public string TransactionKindStep { get; set; }
		public string RequestBody { get; set; }
		public int? ModuleId { get; set; }
		public string RequestUrl { get; set; }
		public string UserClaim { get; set; }
		public string RequesterNodeKey { get; set; }
		public DateTime RequesterNodeStartDateTime { get; set; }
		public bool BypassTrxDate { get; set; } = false;
		public bool Reversible { get; set; } = true;
		public bool? IrReversibleByClient { get; set; }
		public string TrackerId { get; set; }

	}
	public class RequestTransactionViewModel
	{
		public string RequestTransactionId { get; set; }

	}
	public class GetRequestTransactionModel : BaseTransaction
	{
		public string TransactionKind { get; set; }

	}
	public class TransactionSmallViewModel : BaseTransaction
	{
		public string Body { get; set; }
		public string ReqBody { get; set; }
		public TransactionState? State { get; set; }
		public DateTime InsertDate { get; set; }//insert Time to DB
		public DateTime? UpdatedDateTime { get; set; } // update By BTM Listener
		public DateTime? RequestDateTime { get; set; }// req Start in Diagnostic
		public int? RsCode { get; set; }
		public string TransactionKindStep { get; set; }
		public string TransactionKindReversed { get; set; }
		public int ReusedCount { get; set; }
		public bool? IsOriginalTransaction { get; set; } = true;
		public int TrxExtraPartStartIndex { get; set; }
		public string UserClaim { get; set; }
		public bool Reversible { get; set; } = true;
		public bool ReversibleByClient { get; set; } = true;

		public static TransactionSmallViewModel Set(TransactionSmallInsertOrUpdateModel model)
		{
			if (model == null)
				return null;
			return new TransactionSmallViewModel
			{
				TransactionId = model.TransactionId,
				RequestId = model.RequestId,
				ClientId = model.ClientId,
				State = model.State,
				RsCode = 1,
				InsertDate = model.InsertDate,
				Reversible = model.Reversible,
				ReversibleByClient = !model.IrReversibleByClient.GetValueOrDefault(false)
			};
		}

		public static TransactionSmallViewModel SetFailed(TransactionSmallInsertOrUpdateModel model, int rsCode)
		{
			if (model == null)
				return null;
			return new TransactionSmallViewModel
			{
				TransactionId = model.TransactionId,
				RequestId = model.RequestId,
				ClientId = model.ClientId,
				State = TransactionState.Unkown,
				RsCode = rsCode,
				InsertDate = model.InsertDate,
				ReversibleByClient = !model.IrReversibleByClient.GetValueOrDefault(false)
			};
		}
	}

	[Serializable]
	public class TransactionObject : ITransactionObject
	{
		public int DataKind { get; set; }
		public string MetaData { get; set; }
		public string RequestTransactionId { get; set; }
		public string EndPointAddress { get; set; }
	}
	public class TransactionSmallUpdateModel : TransactionObject
	{
		public int RsCode { get; set; }
		public string RequestBody { get; set; }
		public string ResponseBody { get; set; }
		public DateTime RequestDateTime { get; set; }
		public int? ModuleId { get; set; }
		public int? ModuleApiId { get; set; }
		public QueueExecutorZone EsbRequestZone { get; set; }
		public string EsbResponseTimes { get; set; }
		public string ProxyResponseTimes { get; set; }
		public string RequestUrl { get; set; }
		public string TransactionKindStep { get; set; }
		public bool AllowUpdateTranactionState { get; set; } = true;
	}

	public class ReverseTransactionModel : TransactionObject
	{
		public string RequestUrl { get; set; }
		public int? ModuleId { get; set; }
		public int? ModuleApiId { get; set; }
		public QueueExecutorZone EsbRequestZone { get; set; }
	}

	public class UpdateTransactionStateModel
	{
		public string TransactionKindStep { get; set; }
		public string TransactionKindReversed { get; set; }
		public string ReversedObject { get; set; }
		public string RequestId { get; set; }
		public string TransactionId { get; set; }
		public TransactionState? State { get; set; }
	}
}
