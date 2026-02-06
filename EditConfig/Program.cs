using System.Text;
using EditConfig.Helpers;

var rootDirectory = @"D:\esb\InternalTeam\Mediators\";

var mediatorFiles = Helper.GetMediatorFilesWithPattern(rootDirectory);

var exportText = new StringBuilder();

foreach (var mediatorFile in mediatorFiles)
{
    var variableNames = Helper.GetVariableNames(mediatorFile);

    (string nameSpace, List<string> keys) = Helper.GetNameSpaceAndKeys(mediatorFile, variableNames);
    exportText
   .AppendLine($"Namespace: {nameSpace}")
   .AppendLine($"Keys: {string.Join(", ", keys)}")
   .AppendLine("---------------------------------");
    Helper.ReplaceIntoApiOptions(mediatorFile);
}
Helper.SaveAsFile("output-requestManager", exportText.ToString());

Console.WriteLine("done!");
