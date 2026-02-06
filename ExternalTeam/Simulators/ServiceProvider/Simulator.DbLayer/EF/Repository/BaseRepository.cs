using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Simulator.DbLayer.EF.Infrastructure;
using Simulator.Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Simulator.DbLayer.EF.Repository
{
    public abstract class BaseRepository<T> where T : class
    {
        protected abstract DbResultFailed<bool> GetErrorMessage(Exception ex, DbResultFailed<bool> result, T entity = null);

        public DbResultFailed<bool> TranslateException(Exception ex, T entity = null)
        {
            var result = new DbResultFailed<bool>(message: ex.Message);

            if (ex is DbUpdateException)
            {
                Exception sqlException = FindInnerException(ex);
                if (sqlException is SqlException)
                {
                    result = GetErrorMessage(sqlException as SqlException, result, entity);
                }
                return result;
            }
            result = GetErrorMessage(ex, result, entity);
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
