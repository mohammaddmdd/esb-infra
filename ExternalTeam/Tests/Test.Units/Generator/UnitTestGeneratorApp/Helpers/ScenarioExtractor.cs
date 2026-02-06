using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using UnitTest.Interfaces;
using UnitTestGeneratorApp.Enums;


namespace UnitTestGenerator.Helpers
{
    public static class ScenarioExtractor
    {
        public static string TraverseAttributes(PropertyInfo prp, string name)
        {
            var sb = new StringBuilder();

            foreach (var attr in prp.CustomAttributes)
            {
                if (attr.AttributeType.Name == "JsonPropertyAttribute" && attr?.NamedArguments != null && attr.NamedArguments.Any() && attr.NamedArguments.FirstOrDefault().MemberName == "Required")
                {
                    var required = Generator.CreateRequired(name);
                    sb.AppendLine(required);
                }

                if (attr.AttributeType.Name == "JsonConverterAttribute" && attr?.ConstructorArguments != null && attr.ConstructorArguments.Any())
                {
                    var condition = ((IReadOnlyCollection<CustomAttributeTypedArgument>)attr.ConstructorArguments.LastOrDefault().Value).LastOrDefault().Value.ToSafeString();
                    var conditions = condition.Split(';');

                    foreach (var item in conditions)
                    {
                        var cnd = item.Split("=>").FirstOrDefault();
                        var code = item.Split("=>").LastOrDefault().ToSafeInt();
                        if (cnd.ToLower() == "nonemptystring")
                        {
                            var notEntered = Generator.CreateRequiredParameterIsNotEntered(name, code);
                            sb.AppendLine(notEntered);
                        }

                        if (cnd.ToLower() == "numericstring" || cnd.ToLower() == "nonemptynumericstring")
                        {
                            if (condition.Split(';').Any(c => c.Contains("length", StringComparison.OrdinalIgnoreCase)))
                            {
                                var lenCode = condition.Split(';').FirstOrDefault(c => c.Contains("length", StringComparison.OrdinalIgnoreCase)).Split("=>").LastOrDefault().ToSafeInt();
                                var group = Regex.Match(condition.Split(';').FirstOrDefault(c => c.Contains("length", StringComparison.OrdinalIgnoreCase)), @"Length\((\d*):(\d*)\)", RegexOptions.IgnoreCase).Groups;
                                int length = 0;

                                if (!string.IsNullOrWhiteSpace(group[1].Value) && group[1].Value.ToSafeInt() != 0)
                                {
                                    length = group[1].Value.ToSafeInt();
                                    var notValidLength = Generator.CreateInvalidNumericLength(name, lenCode, group[1].Value.ToSafeInt() - 1);
                                    sb.AppendLine(notValidLength);
                                }
                                if (!string.IsNullOrWhiteSpace(group[2].Value) && group[2].Value.ToSafeInt() != 0)
                                {
                                    length = group[2].Value.ToSafeInt();
                                    var notValidLength = Generator.CreateInvalidNumericLength(name, lenCode, group[2].Value.ToSafeInt() + 1);
                                    sb.AppendLine(notValidLength);
                                }

                                var notEntered = Generator.CreateNumericStringWithLength(name, code, length);
                                sb.AppendLine(notEntered);
                            }
                            else
                            {
                                var notEntered = Generator.CreateNumericString(name, code);
                                sb.AppendLine(notEntered);
                            }
                        }

                        if (Regex.Match(cnd, @"Length\((\d)*:(\d)*\)", RegexOptions.IgnoreCase).Success)
                        {
                            if (!condition.Split(';').Any(c => c.Contains("numericstring", StringComparison.OrdinalIgnoreCase) || c.Contains("nonemptynumericstring", StringComparison.OrdinalIgnoreCase)))
                            {
                                var group = Regex.Match(cnd, @"Length\((\d*):(\d*)\)", RegexOptions.IgnoreCase).Groups;

                                if (!string.IsNullOrWhiteSpace(group[1].Value) && group[1].Value.ToSafeInt() != 0)
                                {
                                    var notValidLength = Generator.CreateInvalidLength(name, code, group[1].Value.ToSafeInt() - 1);
                                    sb.AppendLine(notValidLength);
                                }
                                if (!string.IsNullOrWhiteSpace(group[2].Value) && group[2].Value.ToSafeInt() != 0)
                                {
                                    var notValidLength = Generator.CreateInvalidLength(name, code, group[2].Value.ToSafeInt() + 1);
                                    sb.AppendLine(notValidLength);
                                }
                            }

                            if (prp.PropertyType == typeof(int?) || prp.PropertyType == typeof(long?) || prp.PropertyType == typeof(int) || prp.PropertyType == typeof(long))
                            {
                                var group = Regex.Match(cnd, @"Length\((\d*):(\d*)\)", RegexOptions.IgnoreCase).Groups;

                                if (!string.IsNullOrWhiteSpace(group[1].Value) && group[1].Value.ToSafeInt() != 0)
                                {
                                    var notValidLength = Generator.CreateInvalidLengthNumeric(name, code, group[1].Value.ToSafeInt() - 1);
                                    sb.AppendLine(notValidLength);
                                }
                                if (!string.IsNullOrWhiteSpace(group[2].Value) && group[2].Value.ToSafeInt() != 0)
                                {
                                    var notValidLength = Generator.CreateInvalidLengthNumeric(name, code, group[2].Value.ToSafeInt() + 1);
                                    sb.AppendLine(notValidLength);
                                }
                            }
                        }

                        if (Regex.Match(cnd, @"PDateTime\(\w*\)", RegexOptions.IgnoreCase).Success)
                        {
                            if (cnd.Contains("yy", StringComparison.OrdinalIgnoreCase))
                                cnd = cnd.Replace("yy", "", StringComparison.OrdinalIgnoreCase);
                            var format = Regex.Match(cnd, @"PDateTime\((\w*)\)", RegexOptions.IgnoreCase).Groups.Values.LastOrDefault().Value;
                            var notValidDate = Generator.CreateInvalidPDateTime(name, code, format);
                            sb.AppendLine(notValidDate);
                        }

                        if (Regex.Match(cnd, @"Range\((\d)*::(\d)*\)", RegexOptions.IgnoreCase).Success)
                        {
                            var rangeGroup = Regex.Match(cnd, @"Range\((\d*)::(\d*)\)", RegexOptions.IgnoreCase).Groups;

                            if (!string.IsNullOrWhiteSpace(rangeGroup[1].Value))
                            {
                                var notValidRange = Generator.CreateInvalidRange(name, code, rangeGroup[1].Value.ToSafeLong() - 5, rangeGroup[1].Value.ToSafeLong() - 1);
                                sb.AppendLine(notValidRange);
                            }
                            if (!string.IsNullOrWhiteSpace(rangeGroup[2].Value))
                            {
                                var notValidRange = Generator.CreateInvalidRange(name, code, rangeGroup[2].Value.ToSafeLong() + 1, rangeGroup[2].Value.ToSafeLong() + 5);
                                sb.AppendLine(notValidRange);
                            }
                        }

                        if (cnd.Contains("WhiteList", StringComparison.OrdinalIgnoreCase))
                        {
                            var wl = cnd.Replace("WhiteList(", "").Replace(")", "", StringComparison.OrdinalIgnoreCase).Split(',');
                            if (wl.All(w => long.TryParse(w, out _)))
                            {
                                long rnd = 0;
                                do
                                {
                                    switch (prp.PropertyType.Name)
                                    {
                                        case "Int64":
                                            rnd = new Random().NextInt64();
                                            break;
                                        case "Int32":
                                            rnd = new Random().NextInt64(int.MinValue, int.MaxValue);
                                            break;
                                        default:
                                            break;
                                    }
                                } while (wl.Any(w => w.ToSafeLong() == rnd));

                                var notValidValue = Generator.CreateInvalidWhitelist(name, code, rnd);
                                sb.AppendLine(notValidValue);
                            }
                            else
                            {
                                var notValidValue = Generator.CreateInvalidStringWhitelist(name, code, wl.FirstOrDefault().Length);
                                sb.AppendLine(notValidValue);
                            }
                        }
                    }
                }
            }

            return sb.ToString();

        }

        public static void CheckPropType(Type cls, StringBuilder sbPath, StringBuilder mediateTheorySb, string pathTxt, bool internalCall)
        {
            foreach (var prp in cls.GetProperties())
            {
                string result = string.Empty;
                if (prp.PropertyType.Name == "List`1")
                {
                    result = TraverseAttributes(prp, prp.Name);
                    if (!string.IsNullOrWhiteSpace(result))
                    {
                        mediateTheorySb.AppendLine($@"
        [Theory]
        [MemberData(nameof({cls.Name + prp.Name}Test.InvalidModel), MemberType = typeof({cls.Name + prp.Name}Test))]
        public async Task MediateInFlow_GenerateInvalid{cls.Name + prp.Name}_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);");
                        var totalCnd = Generator.CreateBaseRequestModelBuilderMainPart(cls.Name + prp.Name, pathTxt, result);
                        FileGenerator.CreateRequestModelBuilderProperties(cls.Name + prp.Name, pathTxt, totalCnd);
                    }
                    sbPath.Append(prp.Name + "[0].");
                    CheckPropType(prp.PropertyType.GenericTypeArguments[0], sbPath, mediateTheorySb, pathTxt, true);
                }
                else
                {
                    if (prp.PropertyType == typeof(string) || prp.PropertyType.IsPrimitive)
                    {
                        sbPath.Append(prp.Name);
                        result = ScenarioExtractor.TraverseAttributes(prp, sbPath.ToString().TrimEnd('.'));
                        sbPath.Replace($"{prp.Name}", string.Empty);
                    }
                    else
                    {
                        sbPath.Append(prp.Name + '.');
                        CheckPropType(prp.PropertyType, sbPath, mediateTheorySb, pathTxt, true);
                    }

                    if (!string.IsNullOrWhiteSpace(result))
                    {
                        mediateTheorySb.AppendLine($@"
        [Theory]
        [MemberData(nameof({cls.Name + prp.Name}Test.InvalidModel), MemberType = typeof({cls.Name + prp.Name}Test))]
        public async Task MediateInFlow_GenerateInvalid{cls.Name + prp.Name}_ThrowsException(InputTest inputTest) => await CreateUnSuccess(inputTest);");
                        var totalCnd = Generator.CreateBaseRequestModelBuilderMainPart(cls.Name + prp.Name, pathTxt, result);
                        FileGenerator.CreateRequestModelBuilderProperties(cls.Name + prp.Name, pathTxt, totalCnd);
                    }
                }

                if (!internalCall)
                    sbPath.Clear();
            }
        }

        public static void GeneratePropsWithAttribute(IEnumerable<Type> modelTypes, StringBuilder sbb, string inputTxt, string pathTxt)
        {
            foreach (var item in modelTypes)
            {
                var sb = new StringBuilder();
                foreach (var prp in item.GetProperties())
                {
                    string strPrp;
                    if (prp.PropertyType.Name == "List`1")
                        strPrp = $"\t\tpublic List<{(prp.PropertyType.GenericTypeArguments[0].IsPrimitive || prp.PropertyType.GenericTypeArguments[0].Name == "String" || prp.PropertyType.GenericTypeArguments[0].Name == "ErrorItem" || prp.PropertyType.GenericTypeArguments[0].Name == "ErrorItemWithValue" ? CommonHelper.ConvertToSimple(prp.PropertyType.GenericTypeArguments[0].Name) : prp.PropertyType.GenericTypeArguments[0].Name + "Test")}> {prp.Name} {{ get; set; }}";
                    else if (prp.PropertyType.Name.StartsWith("Dictionary`"))
                        strPrp = $"\t\tpublic Dictionary<{string.Join(',', prp.PropertyType.GenericTypeArguments.Select(d => CommonHelper.ConvertToSimple(d.Name)))}> {prp.Name} {{ get; set; }}";
                    else if (prp.PropertyType.Name.StartsWith("Nullable`"))
                        strPrp = $"\t\tpublic {CommonHelper.ConvertToSimple(prp.PropertyType.GenericTypeArguments[0].Name) + '?'} {prp.Name} {{ get; set; }}";
                    else if (prp.PropertyType.IsClass && prp.PropertyType.Name != "String")
                        strPrp = $"\t\tpublic {prp.PropertyType.Name}Test {prp.Name} {{ get; set; }}";
                    else
                        strPrp = $"\t\tpublic {CommonHelper.ConvertToSimple(prp.PropertyType.Name)} {prp.Name} {{ get; set; }}";

                    if (prp.CustomAttributes.Any(a => a.AttributeType.Name == "JsonPropertyAttribute" && a.ConstructorArguments.Any(c => c.ArgumentType == typeof(string))))
                        sb.AppendLine($"\t\t[JsonProperty({prp.CustomAttributes.FirstOrDefault(a => a.AttributeType.Name == "JsonPropertyAttribute" && a.ConstructorArguments.Any(c => c.ArgumentType == typeof(string))).ConstructorArguments[0]})]");
                    else
                        sb.AppendLine($"\t\t[JsonProperty(\"{prp.Name}\")]");

                    sb.AppendLine(strPrp);

                    if (item.Name.ToLower() == (string.IsNullOrWhiteSpace(inputTxt) ? "inputrequest" : inputTxt.ToLower()))
                        sbb.AppendLine($"\t\t\tAssert.Equal(inputTest.RequestBody.GetJsonStrPropValue(\"{prp.Name}\"), actual[\"{prp.Name}\"]);");
                }

                var model = Generator.CreateModel(item.Name, pathTxt, sb.ToString());
                FileGenerator.CreateModels(item.Name + "Test", pathTxt, model);
            }
        }

        public static async Task<byte[]> ExecuteDbRequest(string name, string version, IDataBaseEngineHandler _dataBaseEngineHandler)
        {
            var request = DbRequestModel.DbRequestModel.Create(
                 connectionName: "ESBDB",
                 timeOut: 120,
                 maxRetryCount: 2,
                 commandText: CreateESBQuery(),
                 parameters: new Dictionary<string, object>()
                 {
                     { "MediatorName", $"{name}.dll" },
                     { "Version", version },
                 },
                 dbKind: (DbKind)Enum.Parse(typeof(DbKind), "Sql"),
                 commandOperator: DbCommandOperator.ExecuteScalarAsync,
                 useSingletonConnection: true
             );

            var queryResult = (await _dataBaseEngineHandler.ComputeAsync(request))?.ToString();
            var fileBytes = queryResult != null ? Convert.FromBase64String(queryResult) : null;
            return fileBytes;
        }

        public static string CreateESBQuery()
        {
            return $@"Select	Base64File
  From		[EsbEndVersion].[dbo].[Files]
  Where		[Filename]	=	@MediatorName
  And		VersionFile	=	@Version";
        }
    }
}
