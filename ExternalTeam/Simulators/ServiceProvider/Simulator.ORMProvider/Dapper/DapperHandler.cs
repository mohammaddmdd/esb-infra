using Microsoft.Extensions.Logging;
using Simulator.ORMProvider.Models;
using Simulator.Shared.Interfaces;
using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace Simulator.ORMProvider.Dapper
{
    public class DapperHandler : BaseDapper, IDapperHandler
    {
        public DapperHandler(ILogger<DapperHandler> logger) : base(logger)
        {
        }

        public async Task<object> RunAsync(IDbConnection connection, IDbRequestModel requestDb)
        {
            Logger.LogInformation($"Dapper RunAsync Operator:{requestDb.CommandOperator} - timeOut:{requestDb.TimeOut}");
            object response = null;
            try
            {
                switch (requestDb.CommandOperator)
                {
                    case "executeasynclist":
                        {
                            response = await ExecuteAsync(connection, requestDb.CommandText, requestDb.ParamList, requestDb.TimeOut, requestDb.CommandType);
                            break;
                        }
                    case "executeasync":
                        {
                            response = await ExecuteAsync(connection, requestDb.CommandText, requestDb.Parameters, requestDb.TimeOut, requestDb.CommandType);
                            break;
                        }
                    case "executescalarasync":
                        {
                            response = await ExecuteScalarAsync(connection, requestDb.CommandText, requestDb.Parameters, requestDb.TimeOut, requestDb.CommandType);
                            break;
                        }
                    case "queryasync":
                        {
                            response = await QueryAsync(connection, requestDb.CommandText, requestDb.Parameters, requestDb.TimeOut, requestDb.CommandType);
                            break;
                        }
                }
            }
            catch (ExternalException ex)
            {
                throw;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $"Error dapper RunAsync -- {ex.Message}");
                throw;
            }

            return response;
        }
    }
}
