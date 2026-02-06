using AutoMapper;
using ServiceBus.ApiGateway.Business.DashboardException;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Dashboard;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Infra.DataContext.EF;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using ServiceBus.ApiGateway.Core.Business.DashboardModels.GridDataModels;
using ServiceBus.ApiGateway.Business.Service;
using StackExchange.Redis;
using System.Linq.Expressions;

namespace ServiceBus.ApiGateway.Business.Dashboard
{
	public class ClientService : IClientService
	{
		#region properties & constructors 
		private readonly BaseContext context;
		private readonly IClientExceptionFactory _clientExceptionFactory;
		private readonly IDashboardCacheService cacheService;
		private readonly IMapper mapper;
		private readonly ILogger<ClientService> _logger;
		private readonly IGridRequestQueryMaker _gridRequestQueryMaker;
		private readonly IBulkUpdateFieldService _bulkUpdateFieldService;
		private readonly ICustomerExceptionFactory _customerExceptionFactory;

		public ClientService(BaseContext context, IClientExceptionFactory clientExceptionFactory,
							 IDashboardCacheService cacheService, IMapper mapper, ILogger<ClientService> logger,
							 IGridRequestQueryMaker gridRequestQueryMaker, IBulkUpdateFieldService bulkUpdateFieldService,
							 ICustomerExceptionFactory customerExceptionFactory)
		{
			this.context = context;
			_clientExceptionFactory = clientExceptionFactory;
			this.cacheService = cacheService;
			this.mapper = mapper;
			_logger = logger;
			_gridRequestQueryMaker = gridRequestQueryMaker;
			_bulkUpdateFieldService = bulkUpdateFieldService;
			_customerExceptionFactory = customerExceptionFactory;
		}
		#endregion

		#region client services
		public async Task<Client> GetClientByIdAsync(int clientId)
		{
			//var client = await context.Clients.FindAsync(clientId);
			var client = await context.Clients
				.Include(s => s.Customer)
				.FirstOrDefaultAsync(x => x.Id == clientId);

			if (client == null)
			{
				throw _clientExceptionFactory.ClientNotFound(clientId);
			}

			return client;
		}

		//public Task<List<Client>> GetClientListAsync(int? customerId, string apiKey, string clientName)
		//{
		//    IQueryable<Client> query = context.Clients.Include(c => c.Customer);

		//    if (customerId.HasValue)
		//    {
		//        query = query.Where(c => c.CustomerId == customerId);
		//    }

		//    if (!string.IsNullOrEmpty(apiKey))
		//    {
		//        query = query.Where(c => c.ApiKey.Contains(apiKey));
		//    }

		//    if (!string.IsNullOrEmpty(clientName))
		//    {
		//        query = query.Where(c => c.Name.Contains(clientName));
		//    }

		//    return query.ToListAsync();
		//}

		public async Task<GridPageResult<Client>> GetClientsAsync(GridRequestModel request, CancellationToken cancellationToken = default)
		{
			var clientsQuery = context.Clients.Include(x => x.Customer).AsNoTracking();

			clientsQuery = _gridRequestQueryMaker.ApplyAllFilters(clientsQuery, request.Filters);

			var totalCount = await clientsQuery.CountAsync(cancellationToken);

			clientsQuery = _gridRequestQueryMaker.ApplySort<Client>(clientsQuery, request.SortModel);
			clientsQuery = _gridRequestQueryMaker.ApplyPagination<Client>(clientsQuery, request.Page, request.PageSize);

			var items = await clientsQuery.ToListAsync(cancellationToken);

			return new GridPageResult<Client>()
			{
				TotalCount = totalCount,
				Items = items
			};
		}

		public IQueryable<Client> GetPagedClients(int? customerId, string apiKey, string clientName)
		{
			IQueryable<Client> query = context.Clients.Include(c => c.Customer);

			if (customerId.HasValue)
				query = query.Where(c => c.CustomerId == customerId);

			if (!string.IsNullOrEmpty(apiKey))
				query = query.Where(c => c.ApiKey.Contains(apiKey));

			if (!string.IsNullOrEmpty(clientName))
				query = query.Where(c => c.Name.Contains(clientName));

			return query;
		}


		public async Task<Client> UpdateClient(ClientUpdateModel clientInfo)
		{
			Client client = await context.Clients.FirstOrDefaultAsync(c => c.Id == clientInfo.Id);

			if (client == null)
				throw _clientExceptionFactory.ClientNotFound(clientInfo.Id);

			int count = await context.Clients.CountAsync(c => c.ApiKey == clientInfo.ApiKey && c.Id != clientInfo.Id);
			if (count > 0)
				throw _clientExceptionFactory.DuplicateApiKey(clientInfo.ApiKey);

			client.Name = clientInfo.Name;
			client.PublicKey = clientInfo.PublicKey;
			client.ApiKey = clientInfo.ApiKey;
			client.Enabled = clientInfo.IsEnabled;
			client.CIFAuthNickname = clientInfo.Nickname;
			client.CryptographyResponsePublicKey = clientInfo.CryptographyResponsePublicKey;
			client.ValidAccounts = clientInfo.ValidAccounts;
			client.OrganizationCode = clientInfo.OrganizationCode;
			client.SSOClientId = clientInfo.SSOClientId;
			client.MobileNumber = clientInfo.MobileNumber;
			client.BasicAuthUsername = clientInfo.BasicAuthUsername;
			client.BasicAuthPassword = clientInfo.BasicAuthPassword;
			client.BasicAuthGateIndex = clientInfo.BasicAuthGateIndex;
			client.BasicAuthGateType = clientInfo.BasicAuthGateType;
			client.CIFStaticPassword = clientInfo.CIFStaticPassword;
			client.CIFAuthPassword = clientInfo.Password;

			try
			{
				await context.SaveChangesAsync(true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "SaveChangeError");
				throw;
			}
			finally
			{
				await cacheService.RemoveClientAsync(client.Id);
			}

			return client;
		}

		public async Task<bool> BulkUpdateEnabledFieldAsync(int? customerId, IEnumerable<int> clientsIds, bool enabled, CancellationToken cancellationToken)
		{
			if (!clientsIds?.Any() ?? false)
				throw new ArgumentException("customers ids to be updated is null or empty.");

			Expression<Func<Client, bool>> filter;

			if (customerId.HasValue)
			{
				bool customerExists = await context.Customers.AnyAsync(c => c.Id == customerId, cancellationToken);

				if (!customerExists)
					throw _customerExceptionFactory.CustomerNotFound(customerId.Value);

				filter = c => c.CustomerId == customerId && clientsIds.Contains(c.Id);
			}
			else
			{
				filter = c => clientsIds.Contains(c.Id);
			}

			int maxClientsToDeleteCacheThreshold = 500;

			List<int> clientsIdsList = await context.Clients
					.Where(filter)
					.Take(maxClientsToDeleteCacheThreshold)
					.Select(c => c.Id)
					.ToListAsync(cancellationToken);

			if (clientsIdsList == null || !clientsIdsList.Any())
				throw new ArgumentException("Not any clients with the requested ids were found");

			if (clientsIdsList.Count < clientsIds.Count())
				throw new ArgumentException("Some of the requested clients were not found.");

			bool result = false;

			try
			{
				result = await _bulkUpdateFieldService.UpdateAsync<Client, int, bool>(context, clientsIds, enabled,
				x => x.Id, x => x.Enabled, cancellationToken: cancellationToken);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "error while bulk updating");
				throw;
			}
			finally
			{
				List<Task> cacheTasks = new();

				foreach (var clientId in clientsIdsList)
				{
					cacheTasks.Add(cacheService.RemoveClientAsync(clientId));
				}

				try
				{
					await Task.WhenAll(cacheTasks);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "error while bulk deleting the caches of the requested clients.");
					throw;
				}
			}

			return result;
		}


		public async Task DeleteClientAsync(int clientId)
		{
			Client client = await context.Clients.FirstOrDefaultAsync(c => c.Id == clientId);
			if (client == null)
				throw _clientExceptionFactory.ClientNotFound(clientId);

			if (await context.Subscriptions.AnyAsync(s => s.Client.Id == clientId))
				throw _clientExceptionFactory.InvalidClientDelete(client.Name, clientId);

			if (await context.ClientBusinessRuleAccesses.AnyAsync(s => s.ParentId == clientId))
				throw _clientExceptionFactory.InvalidClientDelete(client.Name, clientId);


			context.Clients.Remove(client);

			try
			{
				await context.SaveChangesAsync(true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "SaveChangeError");
				throw;
			}
			finally
			{
				await cacheService.RemoveClientAsync(client.Id);
			}
		}

		#endregion

		#region clientIp services
		public async Task<List<ClientIp>> GetClientIpAsync(int clientId)
		{
			var client = await GetClientByIdIfExists(clientId);
			return client.ClientIps;
		}

		public async Task<bool> UpdateClientIpAsync(ClientIpModel clientIpToUpdate)
		{
			var client = await GetClientByIdIfExists(clientIpToUpdate.ClientId);

			var clientIp = client.ClientIps.FirstOrDefault(f => f.Id == clientIpToUpdate.Id);
			if (clientIp == null)
				throw _clientExceptionFactory.ClientIpNotFound(clientIpToUpdate.Id);

			var duplicateIpAddress = client.ClientIps.Any(ip => ip.Id != clientIpToUpdate.Id && ip.IpAddress == clientIpToUpdate.IpAddress);
			if (duplicateIpAddress)
				throw _clientExceptionFactory.DuplicateIpAddress(clientIpToUpdate.IpAddress);

			ValidateClientIpActiveDateTimes(clientIpToUpdate);

			var dbUpdateModel = client.ClientIps.FirstOrDefault(f => f.Id == clientIpToUpdate.Id);
			dbUpdateModel.IpAddress = clientIpToUpdate.IpAddress;
			dbUpdateModel.ActiveFrom = clientIpToUpdate.ActiveFrom;
			dbUpdateModel.ActiveUntil = clientIpToUpdate.ActiveUntil;

			try
			{
				await context.SaveChangesAsync(true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "SaveChangeError");
				throw;
			}
			finally
			{
				await cacheService.RemoveClientAsync(client.Id);
			}
			return true;
		}

		public async Task<bool> AddRangeClientIpAsync(AddRangeClientIpModel model)
		{
			var client = await GetClientByIdIfExists(model.ClientId);

			var alreadyIps = client.ClientIps.Select(clientIp => clientIp.IpAddress).ToList();
			var newIps = model.IpInfo.Select(x => x.IpAddress).Except(alreadyIps).ToList();

			var clientIpDbModels = new List<ClientIp>();
			foreach (var ip in newIps)
				clientIpDbModels.Add(new ClientIp
				{
					ClientId = client.Id,
					IpAddress = ip.Trim(' '),
					ActiveFrom = model.IpInfo.FirstOrDefault(x => x.IpAddress == ip)?.ActiveFrom,
					ActiveUntil = model.IpInfo.FirstOrDefault(x => x.IpAddress == ip)?.ActiveUntil
				});


			client.ClientIps.AddRange(clientIpDbModels);
			try
			{
				await context.SaveChangesAsync(true);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "SaveChangeError");
				throw;
			}
			finally
			{
				await cacheService.RemoveClientAsync(client.Id);
			}
			return true;
		}


		public async Task<bool> DeleteClientIpAsync(IEnumerable<ClientIpModel> model)
		{
			foreach (var item in model)
			{
				var clientIp = await context.ClientIps.FirstOrDefaultAsync(f => f.Id == item.Id);

				if (clientIp == null)
					throw _clientExceptionFactory.ClientIpNotFound(item.Id);

				context.ClientIps.Remove(clientIp);
				try
				{
					await context.SaveChangesAsync(true);
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "SaveChangeError");
					throw;
				}
				finally
				{
					await cacheService.RemoveClientAsync(item.ClientId);
				}
			}

			return true;

		}

		private async Task<Client> GetClientByIdIfExists(int clientId)
		{
			Client client = await FetchClient(clientId);

			if (client == null)
				throw _clientExceptionFactory.ClientNotFound(clientId);
			return client;
		}

		protected virtual async Task<Client> FetchClient(int clientId)
		{
			return await context.Clients.Include(i => i.ClientIps).Include(m => m.ClientAccounts).FirstOrDefaultAsync(c => c.Id == clientId);
		}

		private void ValidateClientIpActiveDateTimes(ClientIpModel clientIpToUpdate)
		{
			var exception = _clientExceptionFactory.InvalidIpActiveDateTime(clientIpToUpdate.IpAddress);

			DateOnly NowDateOnly = DateOnly.FromDateTime(DateTime.Now);

			if (clientIpToUpdate.ActiveUntil != null && DateOnly.FromDateTime(clientIpToUpdate.ActiveUntil.Value) < NowDateOnly)
			{
				throw exception;
			}

			if (clientIpToUpdate.ActiveFrom != null && clientIpToUpdate.ActiveUntil != null && DateOnly.FromDateTime(clientIpToUpdate.ActiveUntil.Value) < DateOnly.FromDateTime(clientIpToUpdate.ActiveFrom.Value))
			{
				throw exception;
			}
		}

		#endregion


		#region clientAccount
		public async Task<List<ClientAccount>> GetClientAccounts(int clientId)
		{
			var client = await GetClientByIdIfExists(clientId);
			return client.ClientAccounts;
		}

		public async Task<bool> DeleteClientAccountAsync(int clientAccountId)
		{
			var clientAccount = await FindClientAccountAsync(clientAccountId);

			context.Remove(clientAccount);
			await context.SaveChangesAsync();
			await cacheService.RemoveAsync(CacheKeys.AccountNoAndCIFStaticPass(clientAccount.Client.CIFStaticPassword, clientAccount.AccountNo));

			return true;
		}

		private async Task<ClientAccount> FindClientAccountAsync(int clientAccountId)
		{
			var clientAccount = await context.ClientAccounts.Include(m => m.Client).SingleOrDefaultAsync(m => m.Id == clientAccountId);
			if (clientAccount == null)
				throw _clientExceptionFactory.ClientAccountNotFound(clientAccountId);
			return clientAccount;
		}

		public async Task<bool> UpdateClientAccountAsync(ClientAccountModel model)
		{
			var clientAccount = await FindClientAccountAsync(model.Id);

			var isExists = await context.ClientAccounts.AnyAsync(m => m.Id != model.Id && m.AccountNo == model.AccountNo && m.ClientId == model.ClientId);
			if (isExists)
				throw _clientExceptionFactory.DuplicateAccountNo(model.AccountNo);

			await cacheService.RemoveAsync(CacheKeys.AccountNoAndCIFStaticPass(clientAccount.Client.CIFStaticPassword, clientAccount.AccountNo));

			clientAccount.AccountNo = model.AccountNo;
			context.Update(clientAccount);
			await context.SaveChangesAsync();

			return true;
		}

		public async Task<bool> AddClientAccountAsync(ClientAccountModel model)
		{
			var client = await GetClientByIdIfExists(model.ClientId);

			var isExists = await context.ClientAccounts.AnyAsync(m => m.AccountNo == model.AccountNo && m.ClientId == model.ClientId);
			if (isExists)
				throw _clientExceptionFactory.DuplicateAccountNo(model.AccountNo);

			var newClient = new ClientAccount
			{
				ClientId = client.Id,
				AccountNo = model.AccountNo
			};
			context.Add(newClient);
			await context.SaveChangesAsync();
			return true;
		}
		#endregion
	}
}