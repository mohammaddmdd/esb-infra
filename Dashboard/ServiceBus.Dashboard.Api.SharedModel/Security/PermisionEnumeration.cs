using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ServiceBus.Dashboard.Api.SharedModel.Security
{
    public enum AccessMode
    {
        View,
        Create,
        Edit,
        Delete,
    }

    public abstract class PermisionEnumeration : IComparable
    {
        public string Key { get; private set; }
        public string Value { get; private set; }
        public AccessType AccessType { get; private set; }
        public AccessGroupType AccessGroupType{ get; private set; }
        public string GetAccessKey(AccessMode accessMode) => $"{AccessGroupType.ToString()}:{Key}_{AccessType.ToString()}_{accessMode.ToString()}";
        protected PermisionEnumeration(string key, string value, AccessType accessType, AccessGroupType accessGroupType) => 
            (Key, Value, AccessType, AccessGroupType) = (key, value, accessType, accessGroupType);

        public override string ToString() => Key;

        public static IEnumerable<T> GetAll<T>() where T : PermisionEnumeration =>
            typeof(T).GetFields(BindingFlags.Public |
                                BindingFlags.Static |
                                BindingFlags.DeclaredOnly)
                     .Select(f => f.GetValue(null))
                     .Cast<T>();

        public override bool Equals(object obj)
        {
            if (obj is not PermisionEnumeration otherValue)
            {
                return false;
            }

            var typeMatches = GetType().Equals(obj.GetType());
            var valueMatches = Key.Equals(otherValue.Key);

            return typeMatches && valueMatches;
        }

        public int CompareTo(object other) => Key.CompareTo(((PermisionEnumeration)other).Key);

        // Other utility methods ...
    }
}
