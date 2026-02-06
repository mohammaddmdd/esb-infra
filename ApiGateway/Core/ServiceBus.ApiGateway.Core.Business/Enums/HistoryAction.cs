using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Enums
{
    //public enum HistoryAction
    //{
    //    [Description("ایجاد")]
    //    Add,
    //    [Description("ویرایش")]
    //    Edit,
    //    [Description("حذف")]
    //    Delete
    //}

    public static class HistoryAction
    {
        public const string Add = "Add";
        public const string Edit = "Edit";
        public const string Delete = "Delete";
    }
}
