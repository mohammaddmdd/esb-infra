using AutoFixture;
using Newtonsoft.Json;
using ScenarioGenerator.ExcelServices;
using ScenarioGenerator.Providers;
using ScenarioGenerator.Resources;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace ScenarioGenerator.ScenarioGenerators
{
    public class TestScenarioGenerator<T> where T : class, new()
    {
        #region Fields

        public static IFixture Fixture { get; set; }

        private static string PropertyPath { get; set; }

        public static List<TestScenarioItem> TestScenarioItems { get; set; }

        #endregion

        #region Constructor

        static TestScenarioGenerator()
        {
            Fixture = new Fixture { RepeatCount = 1 };
            TestScenarioItems = new List<TestScenarioItem>();
        }

        #endregion

        #region Main Methods

        public static async Task<byte[]> GetTestScenario(ScenarioInputModel inputScenarioParam)
        {
            var model = Fixture.Build<T>().Create();
            SetTestScenario(model);

            var excelItems = GenerateScenarios(inputScenarioParam, TestScenarioItems);
            var excelFile = await ExportService.ExportToXlsxAsync(excelItems);

            return excelFile;
        }

        private static T SetTestScenario<T>(T model, bool isList = false, bool isNested = false, string propertyName = null)
        {
            if (model == null) return model;

            if (isNested)
            {
                if (isList)
                    PropertyPath += propertyName + "[0].";
                else
                    PropertyPath += propertyName + ".";
            }

            var properties = model.GetType().GetProperties();
            foreach (var propertyInfo in properties)
            {
                var propertyValue = propertyInfo.GetValue(model);
                Type propertyType = propertyInfo.PropertyType;

                if (IsRequiredProperty(propertyInfo))
                {
                    AddParamNotEnteredTestScenario(propertyInfo.Name, PropertyPath + propertyInfo.Name);
                    AddNullTestScenario(propertyInfo.Name, PropertyPath + propertyInfo.Name);
                }

                if (propertyValue is IList)
                {
                    if (IsRequiredProperty(propertyInfo))
                        AddEmptyListOrArrayTestScenario(propertyInfo.Name, PropertyPath + propertyInfo.Name);

                    if (propertyType.IsArray)
                    {
                        var elementType = propertyType.GetElementType();
                        if (elementType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            var listObject = propertyValue as IList;
                            SetTestScenario(listObject[0], true, true, propertyInfo.Name);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                    else if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        Type itemType = propertyType.GetGenericArguments()[0];
                        if (itemType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                        {
                            var listObject = propertyValue as IList;
                            SetTestScenario(listObject[0], true, true, propertyInfo.Name);
                            propertyInfo.SetValue(model, listObject);
                        }
                    }
                }
                else if (propertyType.IsClass && !propertyType.FullName.Contains("System.String") && !propertyType.FullName.Contains("System.Object"))
                {
                    var recursiveObject = SetTestScenario(propertyValue, false, true, propertyInfo.Name);
                    propertyInfo.SetValue(model, recursiveObject);
                }
                else
                    FindEsbValidationAndAddScenario(propertyInfo, PropertyPath);
            }

            PropertyPath = SetPropertyCurrentPath(PropertyPath);

            return model;
        }

        #endregion

        #region Helper Methods

        private static string SetPropertyCurrentPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return path;

            path = path.Remove(path.Length - 1);
            var dotLastIndex = path.LastIndexOf('.');
            path = path.Remove(dotLastIndex + 1);

            return path;
        }

        private static bool IsRequiredProperty(PropertyInfo propertyInfo)
        {
            var customAttributes = propertyInfo.GetCustomAttributes().ToList();
            foreach (var customAttribute in customAttributes)
            {
                if (customAttribute != null && customAttribute is JsonPropertyAttribute jsonPropertyAttribute && jsonPropertyAttribute.Required == Required.Always)
                {
                    return true;
                }
            }

            return false;
        }

        private static Dictionary<ScenarioTypes, string> FindEsbValidationAndAddScenario(PropertyInfo propertyInfo, string propertyPath)
        {
            var validations = new Dictionary<ScenarioTypes, string>();

            var customAttributes = propertyInfo.GetCustomAttributes().ToList();
            foreach (var customAttribute in customAttributes)
            {
                if (customAttribute != null && customAttribute is JsonConverterAttribute jsonConverterAttribute)
                {
                    var attributes = Convert.ToString(jsonConverterAttribute.ConverterParameters?.FirstOrDefault()).Trim().Split(";");
                    foreach (var item in attributes)
                    {
                        var attributeItems = item.Split("=>");

                        if (item.Contains("NonEmptyString"))
                        {
                            AddStringEmptyTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1]);
                            AddStringWhiteSpaceTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1]);
                        }
                        if (item.Contains("DateTime(yyyy/MM/dd)") && !item.Contains("PDateTime(yyyy/MM/dd)"))
                        {
                            AddDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd");
                        }
                        if (item.Contains("DateTime(yyyy/MM/dd HH:mm)") && !item.Contains("PDateTime(yyyy/MM/dd HH:mm)"))
                        {
                            AddDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd HH:mm");
                        }
                        if (item.Contains("DateTime(yyyy/MM/dd HH:mm:ss)") && !item.Contains("PDateTime(yyyy/MM/dd HH:mm:ss)"))
                        {
                            AddDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd HH:mm:ss");
                        }
                        if (item.Contains("DateTime(yyyy/MM/dd HH:mm:ss.fff)") && !item.Contains("PDateTime(yyyy/MM/dd HH:mm:ss.fff)"))
                        {
                            AddDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd HH:mm:ss.fff");
                        }
                        if (item.Contains("PDateTime(yyyy/MM/dd)"))
                        {
                            AddPDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd");
                        }
                        if (item.Contains("PDateTime(yyyy/MM/dd HH:mm)"))
                        {
                            AddPDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd HH:mm");
                        }
                        if (item.Contains("PDateTime(yyyy/MM/dd HH:mm:ss)"))
                        {
                            AddPDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd HH:mm:ss");
                        }
                        if (item.Contains("PDateTime(yyyy/MM/dd HH:mm:ss.fff)"))
                        {
                            AddPDateTimeTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1], "yyyy/MM/dd HH:mm:ss.fff");
                        }
                        if (item.Contains("NumericString"))
                        {
                            AddNumericStringTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, string.IsNullOrWhiteSpace(attributeItems[1]) ? RsCodeResource.WrongInputParameters : attributeItems[1]);
                        }
                        if (item.Contains("WhiteList"))
                        {
                            AddWhiteListTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, item.Substring(item.IndexOf("(") + 1, item.IndexOf(")") - item.IndexOf("(") - 1));
                        }
                        else if (item.Contains("Length"))
                        {
                            var minLength = int.TryParse(item.Substring(item.IndexOf("(") + 1, item.IndexOf(":") - item.IndexOf("(") - 1), out int min) ? min : 0;
                            var maxLength = int.TryParse(item.Substring(item.IndexOf(":") + 1, item.IndexOf(")") - item.IndexOf(":") - 1), out int max) ? max : 0;

                            AddLengthTestScenario(propertyInfo.Name, propertyPath + propertyInfo.Name, $"[{(minLength.ToString() != "0" ? minLength.ToString() : string.Empty)},{(maxLength.ToString() != "0" ? maxLength.ToString() : string.Empty)}]");
                        }
                    }
                }
            }

            return validations;
        }

        #endregion

        #region Add Test Scenario Items

        private static void AddParamNotEnteredTestScenario(string propertyName, string propertyPath)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.ParamNotEntered,
                ErrorListCode = RsCodeResource.WrongInputParameters,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = "عدم ارسال پارامتر",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddNullTestScenario(string propertyName, string propertyPath)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.Null,
                ErrorListCode = RsCodeResource.WrongInputParameters,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = "null",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddStringEmptyTestScenario(string propertyName, string propertyPath, string errorListCode)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.StringEmpty,
                ErrorListCode = errorListCode,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = "\"\"",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddStringWhiteSpaceTestScenario(string propertyName, string propertyPath, string errorListCode)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.StringWhiteSpace,
                ErrorListCode = errorListCode,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = "\" \"",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddEmptyListOrArrayTestScenario(string propertyName, string propertyPath)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.EmptyListOrArray,
                ErrorListCode = RsCodeResource.WrongInputParameters,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = "[]",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddDateTimeTestScenario(string propertyName, string propertyPath, string errorListCode, string dateTimeInvalidFormat)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.DateTime,
                ErrorListCode = errorListCode,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = $"غیر از فرمت تاریخ {dateTimeInvalidFormat}",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddPDateTimeTestScenario(string propertyName, string propertyPath, string errorListCode, string dateTimeInvalidFormat)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.PDateTime,
                ErrorListCode = errorListCode,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = $"غیر از فرمت تاریخ شمسی {dateTimeInvalidFormat}",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddNumericStringTestScenario(string propertyName, string propertyPath, string errorListCode)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.NumericString,
                ErrorListCode = errorListCode,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = "رشته غیر عددی",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddWhiteListTestScenario(string propertyName, string propertyPath, string whiteList)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.WhiteList,
                ErrorListCode = RsCodeResource.WrongInputParameters,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = $"غیر از موارد {whiteList}",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        private static void AddLengthTestScenario(string propertyName, string propertyPath, string length)
        {
            TestScenarioItems.Add(new TestScenarioItem()
            {
                PropertyName = propertyName,
                ScenarioType = ScenarioTypes.Length,
                ErrorListCode = RsCodeResource.WrongInputParameters,
                RsCode = RsCodeResource.WrongInputParameters,
                IsSuccess = false,
                MediatorName = string.Empty,
                PropertyInvalidValue = $"غیر از بازه {length}",
                PropertySummary = propertyName,
                ParamName = propertyName,
                ParamPath = propertyPath
            });
        }

        #endregion

        #region Generate Scenario

        private static string GetInputTextFromFile()
        {
            var filePath = Directory.GetCurrentDirectory() + "\\ScenarioFiles\\" + "InvalidInput.txt";
            return File.ReadAllText(filePath);
        }

        private static Dictionary<string, string> GetResultTextsFromFile()
        {
            var texts = new Dictionary<string, string>();
            var currentDirectory = Directory.GetCurrentDirectory();

            var itemType = typeof(ConstResultScenarioFiles);
            foreach (var item in itemType.GetFields())
            {
                texts.Add(item.GetRawConstantValue()?.ToString().Replace(".txt", ""), File.ReadAllText(currentDirectory + "\\ScenarioFiles\\" + item.GetRawConstantValue()));
            }

            return texts;
        }

        private static List<ScenarioItemExcelDto> GenerateScenarios(ScenarioInputModel inputScenarioParam, List<TestScenarioItem> scenarioItems)
        {
            List<ScenarioItemExcelDto> itemExcelDtos = new List<ScenarioItemExcelDto>();
            var itemType = typeof(TestScenarioItem);
            var properties = itemType.GetProperties();
            string scenarioDescription;

            foreach (var item in scenarioItems)
            {
                scenarioDescription = GetInputTextFromFile();
                foreach (var prop in properties)
                {
                    scenarioDescription = scenarioDescription.Replace($@"{{{prop.Name}}}", prop.GetValue(item)?.ToString());
                }

                itemExcelDtos.Add(new ScenarioItemExcelDto
                {
                    ScenarioDescription = scenarioDescription,
                    Title = item.PropertyName + " - " + item.ScenarioType,
                    Writer = inputScenarioParam.Writer,
                    DevelopReview = inputScenarioParam.DevelopReview,
                    TestReview = inputScenarioParam.TestReview,
                    Tag = string.Join(Environment.NewLine, inputScenarioParam.Tags.Split(",")),
                    Explain = ""
                });
            }

            var resultScenarioDescriptions = GetResultTextsFromFile();
            foreach (var description in resultScenarioDescriptions)
            {
                scenarioDescription = description.Value;
                if (inputScenarioParam.HasSuccessConditions)
                {
                    scenarioDescription = scenarioDescription.Replace($@"{{{ nameof(inputScenarioParam.SuccessConditions) }}}", inputScenarioParam.SuccessConditions);
                    scenarioDescription = scenarioDescription.Replace($@"{{{nameof(inputScenarioParam.SuccessConditionValues) }}}", inputScenarioParam.SuccessConditionValues);
                }
                else
                {
                    itemType = typeof(OutFlowProvider);
                    var fields = itemType.GetFields();
                    foreach (var field in fields)
                    {
                        if (inputScenarioParam.MediatorNamespace.Contains(field.Name))
                        {
                            var providerItems = (Dictionary<string, string>)field.GetValue(field);
                            foreach (var item in providerItems)
                            {
                                scenarioDescription = scenarioDescription.Replace($@"{{{item.Key}}}", item.Value);
                            }
                        }
                    }
                }

                itemExcelDtos.Add(new ScenarioItemExcelDto
                {
                    ScenarioDescription = scenarioDescription,
                    Title = description.Key,
                    Writer = inputScenarioParam.Writer,
                    DevelopReview = inputScenarioParam.DevelopReview,
                    TestReview = inputScenarioParam.TestReview,
                    Tag = string.Join(Environment.NewLine, inputScenarioParam.Tags.Split(",")),
                    Explain = ""
                });
            }

            return itemExcelDtos;
        }
    }

    #endregion
}