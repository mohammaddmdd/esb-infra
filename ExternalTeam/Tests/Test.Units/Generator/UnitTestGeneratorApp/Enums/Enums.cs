using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestGeneratorApp.Enums
{
    public enum DbKind
    {
        Sql, MySql
    }

    public enum OrmType
    {
        Dapper, Ef
    }

    public enum DbCommandOperator
    {
        ExecuteAsync,
        ExecuteScalarAsync,
        QueryAsync,
        ExecuteAsyncList
    }
}
