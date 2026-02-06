using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.IranianRanking.RegisterStandardReport.Shares
{
    public enum RsCodeType
    {
        UnknownError = 0,
        SuccessResult = 1,
        InvalidData = 1066,
        InvalidServerResponse = 4129,
        FailedResponseFromServiceProvider = 4258,
        InformationNotReceivedFromServerSide = 4952
    }
}
