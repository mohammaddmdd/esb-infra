using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.TransactionIds;
using BTM.Domain.Transactions;
using BTM.Domain.Transactions.Repositories;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.Domain;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Helpers;
using ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services.Commands.Queue;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.DTOs;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using SharedLibrary_Temp;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.Transactions.Services
{
	public class TransactionCommandServices : ITransactionCommandServices
	{
		#region properties & constructors

		private ILogger _logger { get; }
		private readonly Options _options;

		private readonly ITransactionCommandRepository _transactionRepository;
		private readonly ITransactionIdCommandRepository transactionIdRepository;
		private readonly ITransactionQueueHandler _transactionQueueHandler;
		private readonly NodeControlManager nodeControlManager;

		public TransactionCommandServices(
			ITransactionCommandRepository transactionRepository,
			ILogger<TransactionCommandServices> logger,
			Options options,
			ITransactionIdCommandRepository transactionIdRepository,
			ITransactionQueueHandler transactionQueueHandler,
			NodeControlManager nodeControlManager)
		{
			_transactionRepository = transactionRepository;
			_logger = logger;
			_options = options;
			this.transactionIdRepository = transactionIdRepository;
			_transactionQueueHandler = transactionQueueHandler;
			this.nodeControlManager = nodeControlManager;
		}

		#endregion
		public async Task<ApiResult<bool>> UpdateState(UpdateTransactionState model)
		{
			_logger.LogDebug($"RId- {model.TransactionId} - update Trx State. {model.ToSafeJson()}");

			try
			{
				if (string.IsNullOrEmpty(model.TransactionId))
					return await ApiResultFailed<bool>.Create("اطلاعات ورودي اشتباه مي باشد", 1038);

				var trx = await _transactionRepository.GetByTransactionIdAsync(model.TransactionId);

				if (trx == null)
					return await ApiResultFailed<bool>.Create("تراکنش یافت نشد", 1108);

				trx.State = model.State;
				trx.TransactionKindReversed = model.TransactionKindReversed;
				trx.ReversedObject = model.ReversedObject;

				await _transactionRepository.ThraedSafeUpdate();

				return await ApiResultSuccess<bool>.Create(true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"RId- {model.TransactionId} -" + ex.Message);
				return await ApiResultFailed<bool>.Create();
			}
		}

		public async Task<ApiResult<GetOrInserResultDTO>> GetOrInsertVer01(InsertOrUpdateTransaction model)
		{
			_logger.LogDebug($"RId- {model.RequestId} - Ver01 Get Or Insert TrxId {model.TransactionId}");

			ApiResult<GetOrInserResultDTO> result;
			GetOrInserResultDTO resultModel = null;
			try
			{
				var transaction = new Transaction
				{
					TransactionId = model.TransactionId,
					RequestId = model.RequestId,
					InsertDate = model.InsertDate == DateTime.MinValue ? DateTime.Now : model.InsertDate,
					ClientId = model.ClientId,
					State = model.State,
					ModuleApiId = model.ModuleApiId,
					EsbRequestZone = model.ExecutorZone.Serialize(),
					TransactionKindStep = string.IsNullOrWhiteSpace(model.TransactionKindStep) ? null : model.TransactionKindStep,
					RequestBody = model.RequestBody.Length > 4000 ?
							model.RequestBody.Substring(0, 3990) + "..." : model.RequestBody,
					RequestUrl = model.RequestUrl,
					ModuleId = model.ModuleId,
					UserClaim = model.UserClaim,
					TrackerId = model.TrackerId,
					Irreversible = !model.Reversible,
					IrReversibleByClient = model.IrReversibleByClient,
					UpdatedDateTime = model.InsertDate == DateTime.MinValue ? DateTime.Now : model.InsertDate
				};

				bool insertNotExistTrx = true;
				var trxPart = model.TransactionId.SplitString("-").ToList();
				switch (trxPart.Count)
				{
					case 3:
						{
							insertNotExistTrx = await transactionIdRepository.AddIfNotExist(new TransactionId { Id = model.TransactionId }, model.BypassTrxDate, model.RequesterNodeKey, nodeControlManager.GetNodeKey());
							if (!insertNotExistTrx)
							{
								_logger.LogInformation($"RId- {model.RequestId} -Ver01 Delay 3 part Trx Exist DB {model.TransactionId}.");
								await Task.Delay(_options.Btm.ExistsTrxIdDelayShowResult);
							}
							break;
						}
					case 4:
						{
							if (!model.BypassTrxDate && new string(trxPart[2].Take(17).ToArray()).ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime)
							{
								_logger.LogInformation($"RId- {model.RequestId} -Ver01 4 part Trx Archive in {_options.Btm.TrxArchiveDateTime} - {model.TransactionId}.");
								resultModel = SetFailed(model, 1984); //تاریخ تراکنش نا معتبر است
							}
							break;
						}
					default:
						resultModel = SetFailed(model, 1418); //شماره تراکنش نامعتبر است
						break;
				}


				if (resultModel == null)
				{
					if (insertNotExistTrx && await _transactionRepository.AddIfNotExist(transaction, model.RequesterNodeKey, nodeControlManager.GetNodeKey(), model.RequesterNodeStartDateTime, nodeControlManager.GetNodeDetail().StartProcessingDateTime))
					{
						model.InsertDate = transaction.InsertDate;
						resultModel = Set(model);
						_logger.LogInformation($"RId- {model.RequestId} -Ver01 Insert to DB {model.TransactionId}.");
					}
					else
					{
						transaction = await _transactionRepository.GetByTransactionIdAsync(model.TransactionId);
						if (transaction != null)
						{
							var persianDate = _options.Btm.UseTransactionStoryRsCodeFromDate;
							resultModel = GetOrInserResultDTOExtractor.Extract(persianDate, transaction, 0, null);
							_logger.LogInformation($"RId- {model.RequestId} -Ver01 Trx Exist in DB {model.TransactionId}.");
						}
						else
							throw new Exception("Trx not Found");
					}
				}
				result = await ApiResultSuccess<GetOrInserResultDTO>.Create(resultModel);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"RId- {model.RequestId} - Ver01 TrxId {model.TransactionId} -" + ex.Message);
				result = await ApiResultFailed<GetOrInserResultDTO>.Create(ex.Message);
			}
			_logger.LogDebug($"RId- {model.RequestId} - Ver01 TrxId {model.TransactionId} - RsCode:{result?.ResultData?.RsCode}");

			return result;
		}

		public async Task<ApiResult<GetOrInserResultDTO>> GetOrInsertVer02(InsertOrUpdateTransaction model)
		{
			_logger.LogDebug($"RId- {model.RequestId} - Ver02 Get Or Insert TrxId {model.TransactionId}");

			ApiResult<GetOrInserResultDTO> result;
			GetOrInserResultDTO resultModel = null;
			//var watcher = new Stopwatch();
			try
			{
				var transaction = new Transaction
				{
					TransactionId = model.TransactionId,
					RequestId = model.RequestId,
					InsertDate = model.InsertDate == DateTime.MinValue ? DateTime.Now : model.InsertDate,
					ClientId = model.ClientId,
					State = model.State,
					ModuleApiId = model.ModuleApiId,
					EsbRequestZone = model.ExecutorZone.Serialize(),
					TransactionKindStep = string.IsNullOrWhiteSpace(model.TransactionKindStep) ? null : model.TransactionKindStep,
					RequestBody = model.RequestBody.Length > 4000 ?
							model.RequestBody.Substring(0, 3990) + "..." : model.RequestBody,
					RequestUrl = model.RequestUrl,
					ModuleId = model.ModuleId,
					UserClaim = model.UserClaim,
					TrackerId = model.TrackerId,
					Irreversible = !model.Reversible,
					IrReversibleByClient = model.IrReversibleByClient,
					UpdatedDateTime = model.InsertDate == DateTime.MinValue ? DateTime.Now : model.InsertDate
				};

				bool insertNotExistTrx = true;
				var trxPart = model.TransactionId.SplitString("-").ToList();
				switch (trxPart.Count)
				{
					case 3:
						{
							insertNotExistTrx = await transactionIdRepository.AddIfNotExist(new TransactionId { Id = model.TransactionId }, model.BypassTrxDate, model.RequesterNodeKey, nodeControlManager.GetNodeKey());
							if (!insertNotExistTrx)
							{
								_logger.LogInformation($"RId- {model.RequestId} -Ver02 Delay 3 part Trx Exist DB {model.TransactionId}.");
								await Task.Delay(_options.Btm.ExistsTrxIdDelayShowResult);
							}
							break;
						}
					case 4:
						{
							if (!model.BypassTrxDate && new string(trxPart[2].Take(17).ToArray()).ToDateTimeWithFormat("yyyyMMddHHmmssfff", out var dateTimePart) && dateTimePart <= _options.Btm.TrxArchiveDateTime)
							{
								_logger.LogInformation($"RId- {model.RequestId} - Ver02 4 part Trx Archive in {_options.Btm.TrxArchiveDateTime} - {model.TransactionId}.");
								resultModel = SetFailed(model, 1984); //تاریخ تراکنش نا معتبر است
							}
							break;
						}
					default:
						resultModel = SetFailed(model, 1418); //شماره تراکنش نامعتبر است
						break;
				}

				if (resultModel == null)
				{
					if (insertNotExistTrx && await _transactionRepository.AddIfNotExist(transaction, model.RequesterNodeKey, nodeControlManager.GetNodeKey(), model.RequesterNodeStartDateTime, nodeControlManager.GetNodeDetail().StartProcessingDateTime))
					{
						model.InsertDate = transaction.InsertDate;
						resultModel = Set(model);
						_logger.LogInformation($"RId- {model.RequestId} -Ver02 Insert to DB {model.TransactionId}.");
					}
					else
					{
						try
						{
							_logger.LogInformation($"RId- {model.RequestId} -Ver02 Trx Exist in DB {model.TransactionId}.");
							resultModel = await Update(model);
						}
						catch (Exception ex)
						{
							_logger.LogError(ex, $"RId- {model.RequestId} - Req Get TrxId Update {ex.Message}");
							throw;
						}
					}
				}

				result = await ApiResultSuccess<GetOrInserResultDTO>.Create(resultModel);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"RId- {model.RequestId} - Ver02 TrxId {model.TransactionId} -" + ex.Message);
				result = await ApiResultFailed<GetOrInserResultDTO>.Create(ex.Message);
			}
			_logger.LogDebug($"RId- {model.RequestId} - Ver02 TrxId {model.TransactionId} - RsCode:{result?.ResultData?.RsCode}");

			return result;
		}

		public async Task<ApiResult<IEnumerable<object>>> Reverse(ReverseTransactionCommand command)
		{
			var transactionId = string.IsNullOrWhiteSpace(command.TransactionId) ? command.UID : command.TransactionId;
			if (string.IsNullOrWhiteSpace(transactionId))
				return await ApiResultFailed<IEnumerable<object>>.Create();

			var requestId = string.IsNullOrWhiteSpace(command.RequestId)
				? Guid.NewGuid().ToString().Replace("-", "")
				: command.RequestId;

			_logger.LogInformation($"RId- {command.TransactionId} - GeneralRev Trx.");

			var transactionToReverse = new TransactionToReverse
			{

				RequestId = requestId,
				Token = command.Token,
				MessageBody = new MessageBody
				{
					TransactionId = transactionId,
					ForceReverse = command.ForceReverse,
					BtSCall = true
				}
			};

			var response = await _transactionQueueHandler.SendingToQueueWaitForResponse(transactionToReverse);

			if (response.IsSuccess)
				return await ApiResultSuccess<IEnumerable<object>>.Create(response.Data);

			if (string.IsNullOrWhiteSpace(response.Message) && response.RsCode == 0)
				return await ApiResultFailed<IEnumerable<object>>.Create();

			return await ApiResultFailed<IEnumerable<object>>.Create(response.Message, response.RsCode);
		}

		#region PrivateMethods

		private async Task<GetOrInserResultDTO> Update(InsertOrUpdateTransaction model)
		{
			var transaction = await _transactionRepository.GetByTransactionIdAsync(model.TransactionId);

			if (transaction == null)
				throw new Exception("Trx not Found");

			if (transaction.ModuleApiId != model.ModuleApiId)
				return CreateFailedResult(model, transaction);

			try
			{
				return await UpdateTransactionAsync(transaction, model);
			}
			catch (DataHasBeenChangedConcurrencyException)
			{
				await _transactionRepository.ReloadTransaction(transaction);
				return await UpdateTransactionAsync(transaction, model);
			}
		}

		private async Task<GetOrInserResultDTO> UpdateTransactionAsync(Transaction transaction, InsertOrUpdateTransaction model)
		{
			var persianDate = _options.Btm.UseTransactionStoryRsCodeFromDate;
			var defaultRsCode = 0;
			var isOriginalTrx = true;

			if (transaction.State != TransactionState.Reversed &&
				transaction.State != TransactionState.Failed &&
				(transaction.State != TransactionState.InProgress ||
				(transaction.State == TransactionState.InProgress && _options.Btm.InProgressBlockElapsedSecond == 0)))
				return GetOrInserResultDTOExtractor.Extract(persianDate, transaction, defaultRsCode, isOriginalTrx);

			if (
				transaction.State == TransactionState.InProgress &&
				transaction.UpdatedDateTime > DateTime.Now.AddSeconds(-_options.Btm.InProgressBlockElapsedSecond))
			{
				_logger.LogInformation($"RId- {model.RequestId} - TrxIsInprogress but time isnt passed. TrxId: {model.TransactionId}, State: {transaction.State}, Reused: {transaction.ReusedCount}, InProgressBlockElapsedSecond: {_options.Btm.InProgressBlockElapsedSecond}, UpdatedDateTime: {transaction.UpdatedDateTime}.");
				return GetOrInserResultDTOExtractor.Extract(persianDate, transaction, defaultRsCode, isOriginalTrx);
			}

			_logger.LogInformation($"RId- {model.RequestId} -Before TrxId:{model.TransactionId} - State:{transaction.State} - Reused:{transaction.ReusedCount}, InProgressBlockElapsedSecond: {_options.Btm.InProgressBlockElapsedSecond}, UpdatedDateTime: {transaction.UpdatedDateTime}.");

			if (transaction.State == TransactionState.Reversed)
				transaction.ReusedCount++;

			transaction.State = TransactionState.InProgress;
			transaction.RequestId = model.RequestId;
			transaction.UpdatedDateTime = DateTime.Now;
			transaction.UserClaim = model.UserClaim;
			if (await _transactionRepository.ThraedSafeUpdate() > 0)
			{
				defaultRsCode = 1;
				isOriginalTrx = false;
				_logger.LogInformation($"RId- {model.RequestId} -After TrxId:{model.TransactionId} - State:{transaction.State} - Reused:{transaction.ReusedCount}.");
			}
			return GetOrInserResultDTOExtractor.Extract(persianDate, transaction, defaultRsCode, isOriginalTrx);

		}

		private GetOrInserResultDTO CreateFailedResult(InsertOrUpdateTransaction model, Transaction transaction)
		{
			model.InsertDate = transaction.InsertDate;
			_logger.LogInformation($"RId- {model.RequestId} -TrxId:{model.TransactionId} - DBModuleApiId:{transaction.ModuleApiId} - ReqModuleApiId:{model.ModuleApiId}");
			return SetFailed(model, 1480);
		}

		private GetOrInserResultDTO Set(InsertOrUpdateTransaction model)
		{
			if (model == null)
				return null;
			return new GetOrInserResultDTO(new Transaction
			{
				TransactionId = model.TransactionId,
				RequestId = model.RequestId,
				ClientId = model.ClientId,
				State = model.State,
				EsbResponseRsCode = 1,
				InsertDate = model.InsertDate,
				UserClaim = model.UserClaim,
			});
		}

		private GetOrInserResultDTO SetFailed(InsertOrUpdateTransaction model, int rsCode)
		{
			if (model == null)
				return null;
			return new GetOrInserResultDTO(new Transaction
			{
				TransactionId = model.TransactionId,
				RequestId = model.RequestId,
				ClientId = model.ClientId,
				State = TransactionState.Unkown,
				EsbResponseRsCode = rsCode,
				InsertDate = model.InsertDate,
				UserClaim = model.UserClaim,
			});
		}


		#endregion
	}
}
