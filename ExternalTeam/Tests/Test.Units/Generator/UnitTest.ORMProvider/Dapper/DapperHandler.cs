using UnitTest.ORMProvider.Models;
using UnitTest.Interfaces;
using System;
using System.Data;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace UnitTest.ORMProvider.Dapper
{
    public class DapperHandler : BaseDapper, IDapperHandler
    {
        public DapperHandler() : base()
        {
        }

        public async Task<object> RunAsync(IDbConnection connection, IDbRequestModel requestDb)
        {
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
                throw;
            }

            return response;
        }
    }
}
