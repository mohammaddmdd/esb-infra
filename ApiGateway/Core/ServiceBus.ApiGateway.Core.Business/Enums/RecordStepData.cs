using System.ComponentModel;

namespace ServiceBus.ApiGateway.Core.Business.Enums;

/// <summary>
/// This is an enum for saving ModuleApiSteps operation's outgoing data (such as Inflow and Outflow response).
/// </summary>
public enum RecordStepData
{
    [Description("خروجی Pre_InFlow")] PreInFlow = 0,
    [Description("خروجی InFlow")] InFlow = 1,
    [Description("خروجی Post_InFlow")] PostInFlow = 2,
    [Description("خروجی ExecuteRequest")] ExecuteRequest = 3,
    [Description("خروجی Pre_OutFlow")] PreOutFlow = 4,
    [Description("خروجی OutFlow")] OutFlow = 5,
    [Description("خروجی Post_OutFlow")] PostOutFlow = 6,
}
