using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.AsyncRequests;
using BTM.Domain.Transactions;
using BTM.Domain.Transactions.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.BTM.Domain;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.BTS.Contracts._0_Shared;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Query;
using ServiceBus.ApiGateway.BTS.Contracts.AsyncRequests.Query.FilterModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.DbHandlers;
using SharedLibrary_Temp;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ServiceBus.ApiGateway.BTS.ApplicationService.AsyncRequests
{
	public class AsyncRequestQueryServices : IAsyncRequestQueryServices
	{
		#region properties & constructors

		private readonly Options _options;
		private readonly IConfiguration configuration;

		private ILogger _logger { get; }
		private readonly IAsyncRequestQueryRepository _queryRepository;
		private readonly ITransactionQueryReposity _transactionQueryReposity;
		private readonly ArchiveSqlContext archiveSqlContext;

		public AsyncRequestQueryServices(
			IAsyncRequestQueryRepository queryRepository,
			ITransactionQueryReposity transactionReposity,
			ArchiveSqlContext archiveSqlContext,
			Options options,
			IConfiguration configuration,
			ILogger<AsyncRequestQueryServices> logger)
		{
			_queryRepository = queryRepository;
			_transactionQueryReposity = transactionReposity;
			this.archiveSqlContext = archiveSqlContext;
			_options = options;
			this.configuration = configuration;
			_logger = logger;
		}

		#endregion
		private (string message, object response, JObject jObject) GetAsyncResponseMessage(string result, string transactionId)
		{
			(string message, object response, JObject jObject) res = ("", new { IsSuccess = false, Message = "Unknown", RsCode = 0 }, new JObject());
			try
			{
				var responseBodies = result?.JsonDeserialize<ApiResultSuccess<object>>();
				if (responseBodies?.ResultData != null && JToken.Parse(responseBodies?.ResultData.ToJson()) is JArray)
				{
					var responseBodies2 = result?.JsonDeserialize<ApiResultSuccess<List<JObject>>>();
					var responseObject = responseBodies2?.ResultData?
						.FirstOrDefault(r => r.Properties()
									.FirstOrDefault(p => p.Name.ToLowerInvariant() == "transactionid")?.Value.ToSafeString().ToLower() == transactionId.ToLower());

					res = (responseObject["Message"].ToSafeString(), responseObject.ToJson().JsonDeserialize<object>(), responseObject);
				}
				else
				{
					var responseBodies2 = result?.JsonDeserialize<ApiResultSuccess<JObject>>();
					res = (responseBodies2?.ResultData["Message"].ToSafeString(), responseBodies2?.ResultData.ToJson().JsonDeserialize<object>(), responseBodies2?.ResultData);
				}
			}
			catch (Exception ex)
			{
				_logger.LogWarning(ex, ex.Message, ex.StackTrace);
			}

			return res;
		}
		public async Task<(ApiResult<object>,string)> GetAsync(AsyncRequestFilter filter)
		{
			bool IsCheckArchiveContext = configuration.GetSection("IsCheckArchiveContext").Get<bool>();
			_logger.LogDebug($"TrackerId- {filter?.TrackerId} - Start Get AsyncReqReport. IsCheckArchiveContext: {IsCheckArchiveContext.ToString()}");
			ApiResult<object> result = null;
            string settleType = string.Empty;

            //DbHandler dbHandlerOracle = new DbHandler(DbHandler.DbType.Oracle, "");
            //DbHandler dbHandlerSql = new DbHandler(DbHandler.DbType.Sql, "");

            try
            {
				bool isSqlData = false;
				var asyncRequest = await _queryRepository.GetByTrackerIdAsync(filter.TrackerId);
				//var asyncRequest = await dbHandlerOracle.ExecuteFirstAsync<AsyncRequest>("select * from TRANSACTION.ASYNCREQUESTS WHERE trackerid=@trackerid", new { trackerid = filter.TrackerId });
				if (asyncRequest == null && IsCheckArchiveContext)
				{
					asyncRequest = await archiveSqlContext.AsyncRequests.FirstOrDefaultAsync(m => m.TrackerId == filter.TrackerId);
					//asyncRequest = await dbHandlerOracle.ExecuteFirstAsync<AsyncRequest>("select * from [TRANSACTION].ASYNCREQUESTS WHERE trackerid=@trackerid", new { trackerid = filter.TrackerId });
					isSqlData = true;
					_logger.LogDebug($"TrackerId- {filter?.TrackerId} - Fetch from sql");
				}

				if (asyncRequest == null)
					result = await ApiResultFailed<object>.Create("تراکنش یافت نشد", 1108);
				else
				{

					var trxIds = asyncRequest.TransactionIds.SplitString(",").ToList<string>();
					var inProgressCount = trxIds.Count;
					
					List<Transaction> transactions;
					if (!isSqlData)
					{
						var res = await _transactionQueryReposity.GetByTransactionIdsAsync(trxIds, filter.BypassTrxDate);

						transactions = res.Item1; 
						settleType = res.Item2; 

					}
					else
						transactions = await archiveSqlContext.Transactions.Where(a => trxIds.Contains(a.TransactionId)).ToListAsync(); 


					var responseObject = new List<object>();
					foreach (var tid in trxIds)
					{
						var transaction = transactions.FirstOrDefault(f => f.TransactionId == tid);
						var transactionKindStep = transaction?.TransactionKindStep;
						var isCompelete = transaction != null && transaction?.State != TransactionState.Reversing && transaction?.State != TransactionState.Initial && transaction?.State != TransactionState.InProgress;

						if (isCompelete)
						{
							inProgressCount--;
							var response = transaction.ResponseBody.JsonDeserialize<JObject>();
							if (string.IsNullOrEmpty((response.Properties().FirstOrDefault(p => p.Name.ToLowerInvariant() == "transactionid")?.Value).ToSafeString()))
								response.Add(new JProperty("TransactionId", tid));

							response.Add(new JProperty("TransactionKindStep", transactionKindStep));
							responseObject.Add(response);
						}
						else
						{
							if (transaction?.State == TransactionState.Reversing)
							{
								responseObject.Add(JObject.FromObject(new
								{
									IsSuccess = false,
									Message = "تراکنش در حال بازگشت/اصلاحیه می باشد",
									RsCode = 1976,
									TransactionId = tid,
									TransactionKindStep = transactionKindStep
								}));
							}
							else
							{
								var transactionObject = GetAsyncResponseMessage(asyncRequest.ResponseBody, tid).jObject;
								if (transactionObject != null)
								{
                                    if (transaction == null)
                                        inProgressCount--;

                                    responseObject.Add(transactionObject); 
								}
								else
								{
									if (asyncRequest.State != 1)
									{
										responseObject.Add(JObject.FromObject(new
										{
											IsSuccess = false,
											Message = "عملیات در حال انجام می باشد",
											RsCode = 2328,
											TransactionId = tid,
											TransactionKindStep = transactionKindStep
										}));
									}
									else
									{
										if (transaction == null)
											inProgressCount--;

										responseObject.Add(JObject.FromObject(new
										{
											IsSuccess = false,
											Message = "تراکنش یافت نشد",
											RsCode = 1108,
											TransactionId = tid
										}));
									}
								}
							}
						}
					}

					var responseBody = new EsbResponseModel
					{
						IsSuccess = asyncRequest.State == 1 && inProgressCount == 0,
						Message = asyncRequest.State == 1 && inProgressCount == 0 ? "عملیات با موفقیت انجام شد" : "عملیات در حال انجام می باشد",
						RsCode = asyncRequest.State == 1 && inProgressCount == 0 ? 1 : 2328,
						ResultData = responseObject
					};
					result = await ApiResultSuccess<object>.Create(responseBody);
				}
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, $"TrackerId- {filter?.TrackerId} - {ex.Message}");
				result = await ApiResultFailed<object>.Create(ex.Message);
			}

			_logger.LogDebug($"TrackerId- {filter?.TrackerId} - End AsyncReqReport Res: {result?.RsCode}");
			return (result,settleType);
		}
	}
}
