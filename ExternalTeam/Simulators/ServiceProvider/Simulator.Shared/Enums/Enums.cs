using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Simulator.Shared.Enums
{
    public enum State
    {
        Inactive,
        Active,
        IsDeleted
    }

    public enum ExecuteMode
    {
        Normal,
        Success,
        Failed,
        Timeout,
        Random
    }
    public enum RestrictExecuteMode
    {
        Success = 1,
        Failed,
        Timeout=3
    }

    public enum KeyCell
    {
        Header,
        Body,
        QueryString,
        Template
    }

    public enum Operator
    {
        OR,
        AND
    }

    public enum HttpMethod
    {
        GET,
        POST,
        PUT,
        DELETE,
        HEAD,
        OPTIONS,
        PATCH
    }

    public enum FailureType
    {
        BadRequest,
        NotFound,
        Unauthorized,
        PreconditionFailed,
        Forbidden,
        InactiveUser = 3483
    }
    public enum Role
    {
        SuperAdmin,
        Admin,
        User
    }

    public enum DbCommandOperator
    {
        ExecuteAsync,
        ExecuteScalarAsync,
        QueryAsync,
        ExecuteAsyncList
    }

    public enum DbKind
    {
        Sql, MySql
    }

    public enum OrmType
    {
        Dapper, Ef
    }

    public enum TemplateKind
    {
        Normal,
        Harim,
        HarimV1,
        HarimTosan,
        Mana,
        Sahand,
        SwitchTripleDes
    }
}
