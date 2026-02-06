using System.Text.RegularExpressions;

namespace EditConfig.Helpers
{
    public static class Helper
    {

        public static List<string> GetMediatorFilesWithPattern(string rootDirectory)
        {
            var patternRequestManager = @"await(\s+)requestManager.GetMediatorServiceOptions\(\)";
            var patternSystemSettings = @"SystemSettings.RequestManagerOptions.MediatorOptions";

            //var AllDirectories = Directory.EnumerateFiles(rootDirectory, "mediator.cs", SearchOption.AllDirectories);
            var AllDirectories = Directory.EnumerateFiles(rootDirectory, "*.cs", SearchOption.AllDirectories);

            var mediatorFiles = new List<string>();
            foreach (string file in AllDirectories)
            {
                var streamReaderFile = new StreamReader(file);
                string input = streamReaderFile.ReadToEnd();
                streamReaderFile.Close();
                var isMatch = Regex.IsMatch(input, patternRequestManager) || Regex.IsMatch(input, patternSystemSettings);
                if (isMatch)
                {
                    mediatorFiles.Add(file);
                }
            }
            return mediatorFiles;
        }

        public static List<string> GetVariableNames(string file)
        {
            var variableNames = new List<string>();
            var reader = new StreamReader(file);
            var word = "await requestManager.GetMediatorServiceOptions()";

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line)) continue;

                line = Regex.Replace(line.Trim(), @"\s+", " ");
                var words = word.Split(",");
                foreach (var item in words)
                {
                    if (line.Contains(item))
                    {
                        var variableName = Regex.Match(line, @"(\w.*)(?=\=)").Value.Trim().Split(' ').Last();
                        if (!variableNames.Contains(variableName))
                        {
                            variableNames.Add(variableName);
                        }
                    }
                }
            }
            reader.Close();
            return variableNames;
        }

        public static (string nameSpace, List<string> variableNames) GetNameSpaceAndKeys(string file, List<string> variableNames)
        {
            var keys = new List<string>();
            var reader = new StreamReader(file);
            Regex regex;
            List<string> matches;
            string input = reader.ReadToEnd();
            reader.Close();

            //ForRequestManager
            foreach (var variableName in variableNames)
            {
                regex = new Regex($@"(?<={variableName}\[\"")(.*?)(?=\""])");
                matches = regex.Matches(input).Select(match => match.Value).Distinct().ToList();
                keys.AddRange(matches);
            }

            //ForSystemSetting
            regex = new Regex($@"(?<=SystemSettings.RequestManagerOptions.MediatorOptions\[\"")(.*?)(?=\""])");
            matches = regex.Matches(input).Select(match => match.Value).Distinct().ToList();
            keys.AddRange(matches);

            var regexForNameSpace = new Regex($@"(\s+)namespace(\s+)(\w+.*)(\s+)");
            var nameSpace = regexForNameSpace.Match(input).Value.Trim().Split(' ').Last();

            return (nameSpace, keys);
        }

        public static void ReplaceIntoApiOptions(string file)
        {
            var patternRequestManager = @"await(\s+)requestManager.GetMediatorServiceOptions\(\)";
            var patternSystemSettings = @"SystemSettings.RequestManagerOptions.MediatorOptions";
            var replacement = "dispatcherMessage.ApiOptions";

            var reader = new StreamReader(file);
            string input = reader.ReadToEnd();
            reader.Close();
            using var writer = new StreamWriter(file, false);
            {
                string output = Regex.Replace(input, patternRequestManager, replacement);
                output = Regex.Replace(output, patternSystemSettings, replacement);
                writer.Write(output);
            }
            writer.Close();
        }

        public static void SaveAsFile(string fileName, string text)
        {
            var path = @"D:\LogForReplacement\";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            var directory = $"{path}{DateTime.Now:yyyyMMdd-hhmmss}-{fileName}.txt";
            using var writer = new StreamWriter(directory, false);
            writer.Write(text);
            writer.Close();
        }
    }
}
