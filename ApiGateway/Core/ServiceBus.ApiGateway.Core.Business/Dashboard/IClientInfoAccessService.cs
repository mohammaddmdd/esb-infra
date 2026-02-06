using ServiceBus.ApiGateway.Core.Business.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Dashboard
{
	public class ClientInfoAccessDTOV2
	{
		public int Id { get; set; }
		public string UserName { get; set; }
		public string Ip { get; set; }
		public string GateType { get; set; }
		public List<StringPlaceHolder> Accesses { get; set; }

	}

	public class StringPlaceHolder
	{
		public string Value { get; set; }
	}

	public interface IClientInfoAccessService
    {
        Task<List<ClientInfoAccess>> GetClientInfoAccessesAsync();
        Task AddClientInfoAccessAsync(IEnumerable<ClientInfoAccess> clientInfoAccesses);
        Task<ClientInfoAccess> UpdateClientInfoAccess(ClientInfoAccess clientInfoAccess);
        Task DeleteClientInfoAccessAsync(IEnumerable<int> clientInfoAccessId);
        Task<ClientInfoAccess> GetClientInfoAccessAsync(int clientInfoAccessId);

		/// <summary>
		/// V2
		/// </summary>
		
		Task<ClientInfoAccessDTOV2> GetClientInfoAccessV2Async(int clientInfoAccessId);
		Task<ClientInfoAccess> UpdateClientInfoAccessV2Async(ClientInfoAccess clientInfoAccess);

		
	}
}