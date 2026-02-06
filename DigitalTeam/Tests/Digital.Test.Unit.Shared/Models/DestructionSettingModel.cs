using System;

namespace Digital.Test.Unit.Shared.Models
{
    public class DestructionSetting
    {
        /// <summary>
        /// Use dot for hierarchical structure (Example: Personal.Account.Amount)
        /// In case of XML or JSON, If property name contains dot, Wrap it in angle bracket (Example: First.Name => <First.Name>)
        /// If you want to change attribute value in XML, Decorate it with @ (Example: <Amount Ccy="IRR"> => Amount.@Ccy)
        /// </summary>
        public string PropertyName { get; set; }

        /// <summary>
        /// Destructing action on property
        /// </summary>
        public Func<object, dynamic> Destruction { get; set; }

        public static DestructionSetting Set(string propertyName, Func<object, dynamic> destruction = null)
        {
            return new DestructionSetting()
            {
                PropertyName = propertyName,
                Destruction = destruction
            };
        }
    }
}
