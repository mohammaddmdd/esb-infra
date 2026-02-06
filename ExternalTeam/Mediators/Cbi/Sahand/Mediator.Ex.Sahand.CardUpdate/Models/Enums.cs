using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Sahand.CardUpdate
{
    public enum Status
    {
        Success = 0,
        Business = 400,
        Authentication = 401,
        Authorization = 403,
        Timeout = 408,
        InternalServerError = 500
    }
}
