using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;

namespace ServiceBus.ApiGateway.BTM.Persistense.EF._0_Shared.Command
{

    public abstract class EntityDuplicationProtecter<T>
    {
        private const int VoilationOfPrimaryKeyCode = 2627;
        private const int VoilationOfPrimaryKeyCodeOracle = 00001;
        protected abstract Task Add(T entity, string senderNodeKey, string nodeKey, DateTime? senderNodeStartDateTime = null, DateTime? nodeStartDateTime = null);
        protected async Task<bool> AddWithGaurdAsync(T entity, TransactionsContext context, string senderNodeKey, string nodeKey, DateTime? senderNodeStartDateTime = null, DateTime? nodeStartDateTime = null)
        {
            try
            {
                await Add(entity, senderNodeKey, nodeKey, senderNodeStartDateTime, nodeStartDateTime);
                await context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex) when (ex.InnerException is SqlException sqlException && sqlException.Number == VoilationOfPrimaryKeyCode)
            {
                context.ChangeTracker.Clear();
                return false;
            }
            catch (Exception ex) when (ex.InnerException is OracleException oracleException && oracleException.Number == VoilationOfPrimaryKeyCodeOracle)
            {
                context.ChangeTracker.Clear();
                return false;
            }
        }
    }
}
