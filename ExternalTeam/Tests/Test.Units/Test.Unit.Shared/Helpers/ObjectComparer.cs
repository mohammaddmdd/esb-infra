using System;
using System.Linq;
using Newtonsoft.Json;
using System.Reflection;
using System.Collections;
using Test.Unit.Shared.Enums;
using Test.Unit.Shared.Models;
using System.Collections.Generic;

namespace Test.Unit.Shared.Helpers
{
    public class ObjectComparer
    {
        public static List<Conflict> CompareList(dynamic object1, dynamic object2)
        {
            List<Conflict> invalidLists = new List<Conflict>();
            List<dynamic> actual = new List<dynamic>();
            actual.AddRange(object1);
            List<dynamic> expected = new List<dynamic>();
            expected.AddRange(object2);
            int countFirst, countSecond;
            countFirst = actual.Count;
            countSecond = expected.Count;
            if (countFirst == countSecond)
            {
                countFirst = actual.Count - 1;
                while (countFirst > -1)
                {
                    invalidLists = Compare(actual[countFirst], expected[countFirst], invalidLists);

                    countFirst--;
                }
            }
            else
            {
                return invalidLists;
            }
            return invalidLists;
        }

        public static List<Conflict> Compare(object actual, object expected, List<Conflict> invalidLists = null)
        {
            if (invalidLists == null)
                invalidLists = new List<Conflict>();

            if (actual?.GetType().FullName == "System.String" && expected?.GetType().FullName == "System.String")
            {
                if (actual.ToString() != expected.ToString())
                    invalidLists.Add(new Conflict() { KeyName = "Actual", ConflictType = ConflictType.Value, ActualValue = actual, ExpectedValue = expected, });
            }
            else
            {
                var actualProps = actual?.GetType().GetProperties();
                var expectedProps = expected?.GetType().GetProperties();

                var ExpectedExtraProperties = expectedProps?.Where(ep => !actualProps.Any(ap => (ap.GetCustomAttribute(typeof(JsonPropertyAttribute)) != null ? ap.CustomAttributes.FirstOrDefault(a => a.AttributeType == typeof(JsonPropertyAttribute)).ConstructorArguments.FirstOrDefault(a => a.ArgumentType == typeof(string)).Value?.ToString() : ap.Name) == (ep.GetCustomAttribute(typeof(JsonPropertyAttribute)) != null ? ep.CustomAttributes.FirstOrDefault(a => a.AttributeType == typeof(JsonPropertyAttribute)).ConstructorArguments.FirstOrDefault(a => a.ArgumentType == typeof(string)).Value?.ToString() : ep.Name)))?.ToList();
                if (ExpectedExtraProperties != null && ExpectedExtraProperties.Any())
                {
                    foreach (var item in ExpectedExtraProperties)
                    {
                        invalidLists.Add(new Conflict() { KeyName = item.GetCustomAttribute(typeof(JsonPropertyAttribute)) != null ? item.CustomAttributes.FirstOrDefault(a => a.AttributeType == typeof(JsonPropertyAttribute)).ConstructorArguments.FirstOrDefault(a => a.ArgumentType == typeof(string)).Value.ToString() : item.Name, ConflictType = ConflictType.Key, ActualValue = "Not Exist", ExpectedValue = item.GetValue(expected, null) });
                    }
                }

                if (expectedProps != null && expectedProps.Any())

                    foreach (PropertyInfo actualProp in actualProps)
                    {
                        var actualPropName = actualProp.GetCustomAttribute(typeof(JsonPropertyAttribute)) != null ? actualProp.CustomAttributes.FirstOrDefault(a => a.AttributeType == typeof(JsonPropertyAttribute)).ConstructorArguments.FirstOrDefault(a => a.ArgumentType == typeof(string)).Value?.ToString() : actualProp.Name;
                        var matchedExpectedProp = expectedProps.FirstOrDefault(e => e.GetCustomAttribute(typeof(JsonPropertyAttribute)) != null ? e.CustomAttributes.FirstOrDefault(a => a.AttributeType == typeof(JsonPropertyAttribute)).ConstructorArguments.FirstOrDefault(a => a.ArgumentType == typeof(string)).Value?.ToString() == actualPropName : e.Name == actualPropName);
                        if (matchedExpectedProp != null)
                        {
                            Type actualType = actualProp.PropertyType;
                            Type expectedType = matchedExpectedProp.PropertyType;
                            if (actualType.IsGenericType && actualType.GetGenericTypeDefinition() == typeof(List<>))
                            {
                                Type itemActualType = actualProp.PropertyType.GetGenericArguments()[0];
                                Type itemExpectedType = matchedExpectedProp.PropertyType.GetGenericArguments()[0];
                                if (itemActualType.IsClass && !actualProp.PropertyType.FullName.Contains("System.String"))
                                {
                                    List<dynamic> objList1 = new List<object>() { actualProp.GetValue(actual, null) };
                                    List<dynamic> objList2 = new List<object>() { matchedExpectedProp.GetValue(expected, null) };

                                    if (objList1[0] != null && objList2[0] != null)
                                    {
                                        if ((ICollection)objList1[0].Count == (ICollection)objList2[0].Count)
                                        {
                                            var res = CompareList(objList1[0], objList2[0]);
                                            if (res != null)
                                            {
                                                foreach (var item in res)
                                                {
                                                    invalidLists.Add(new Conflict() { KeyName = item.KeyName, ConflictType = item.ConflictType, ActualValue = item.ActualValue, ExpectedValue = item.ExpectedValue });
                                                }
                                            }
                                        }
                                        else
                                            invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Count, ActualValue = objList1[0].Count, ExpectedValue = objList2[0].Count, });
                                    }
                                    else
                                    {
                                        if ((objList1[0] != null && objList2[0] == null) || (objList1[0] == null && objList2[0] != null))
                                            invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Value, ActualValue = objList1[0], ExpectedValue = objList2[0], });
                                    }
                                }
                                else
                                {
                                    if (itemActualType.FullName != itemExpectedType.FullName)
                                    {
                                        invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Type, ActualValue = itemActualType.FullName, ExpectedValue = itemExpectedType.FullName, });
                                    }

                                    IList actualCollection = (IList)actualProp.GetValue(actual, null);
                                    IList expectedCollection = (IList)matchedExpectedProp.GetValue(expected, null);
                                    if (actualCollection != null && expectedCollection != null)
                                    {
                                        if (actualCollection.Count == expectedCollection.Count)
                                        {
                                            for (int i = 0; i < actualCollection.Count; i++)
                                            {
                                                if (actualCollection[i].ToString() != expectedCollection[i].ToString())
                                                {
                                                    invalidLists.Add(new Conflict() { KeyName = actualProp.Name + $"[{i}]", ConflictType = ConflictType.Value, ActualValue = actualCollection[i], ExpectedValue = expectedCollection[i], });
                                                }
                                            }
                                        }
                                        else
                                            invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Count, ActualValue = actualCollection.Count, ExpectedValue = expectedCollection.Count, });
                                    }
                                    else if ((actualCollection != null && expectedCollection == null) || (actualCollection == null && expectedCollection != null))
                                    {
                                        invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Value, ActualValue = actualCollection, ExpectedValue = expectedCollection, });
                                    }
                                }
                            }
                            else if (actualType.IsClass && !actualType.FullName.Contains("System.String"))
                            {
                                var actualClass = actualProp.GetValue(actual, null);
                                var expectedClass = matchedExpectedProp.GetValue(expected, null);
                                if (actualClass != null && expectedClass != null)
                                {
                                    var result = Compare(actualClass, expectedClass);
                                    if (result != null)
                                    {
                                        foreach (var item in result)
                                        {
                                            invalidLists.Add(new Conflict() { KeyName = item.KeyName, ConflictType = ConflictType.Value, ActualValue = item.ActualValue, ExpectedValue = item.ExpectedValue });
                                        }
                                    }
                                }
                            }
                            else
                            {
                                if (actualType.Name != expectedType.Name)
                                {
                                    invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Value, ActualValue = actualType.Name, ExpectedValue = expectedType.Name, });
                                }

                                if (actualProp.GetValue(actual, null) != null && matchedExpectedProp.GetValue(expected, null) != null && !(actualProp.GetValue(actual, null).Equals(matchedExpectedProp.GetValue(expected, null))))
                                {
                                    invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Value, ActualValue = actualProp.GetValue(actual, null), ExpectedValue = matchedExpectedProp.GetValue(expected, null), });
                                }
                                else if ((actualProp.GetValue(actual, null) == null && matchedExpectedProp.GetValue(expected, null) != null) || (actualProp.GetValue(actual, null) != null && matchedExpectedProp.GetValue(expected, null) == null))
                                {
                                    invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Value, ActualValue = actualProp.GetValue(actual, null), ExpectedValue = matchedExpectedProp.GetValue(expected, null), });
                                }
                            }
                        }
                        else
                        {
                            invalidLists.Add(new Conflict() { KeyName = actualProp.Name, ConflictType = ConflictType.Key, ActualValue = actualProp.GetValue(actual, null), ExpectedValue = "Not Exist", });
                        }
                    }
            }

            return invalidLists;
        }
    }
}
