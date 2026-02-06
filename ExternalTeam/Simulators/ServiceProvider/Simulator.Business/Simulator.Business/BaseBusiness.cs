using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Simulator.DbLayer.EF.Infrastructure;
using Simulator.Shared.Models;
using System;

namespace Simulator.Business
{
    public abstract class BaseBusiness<T> where T : class
    {
        public SimulatorDbContext Context { get; set; }
        public BaseBusiness(SimulatorDbContext context)
        {
            Context = context;
        }

        protected abstract ApiResultFailed<bool> GetErrorMessage(Exception ex, ApiResultFailed<bool> result, ILogger logger, T entity = null);

        public ApiResultFailed<bool> TranslateException(Exception ex, ILogger logger, T entity = null)
        {
            var result = new ApiResultFailed<bool>(message: ex.Message);

            if (ex is DbUpdateException)
            {
                Exception sqlException = FindInnerException(ex);
                if (sqlException is SqlException)
                {
                    result = GetErrorMessage(sqlException as SqlException, result, logger, entity);
                }
                return result;
            }
            result = GetErrorMessage(ex, result, logger, entity);
            return result;
        }

        private Exception FindInnerException(Exception ex)
        {
            if (ex.InnerException != null)
                return FindInnerException(ex.InnerException);
            return ex;
        }
    }
}
