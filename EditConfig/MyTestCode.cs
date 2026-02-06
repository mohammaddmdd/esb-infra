using System.Text;

namespace EditConfig
{
    public class MyTestCode
    {
        private static bool CheckFile(string file)
        {
            var reader = new StreamReader(file);
            string input = reader.ReadToEnd();
            //var word = "await requestManager.GetMediatorServiceOptions()";
            var word = "SystemSettings.RequestManagerOptions.MediatorOptions";
            return input.Contains(word);
        }

        private static void SaveData(string fileName, string text)
        {
            var directory = $@"D:\AminData\{fileName}.txt";
            using var writer = new StreamWriter(directory, true);
            writer.Write(text);
            writer.Close();
        }

        public static void GetData()
        {
            var directory = @"D:\esb\InternalTeam\Mediators\";
            var fileName = "*.cs";
            string[] allfiles = Directory.GetFiles(directory, fileName, SearchOption.AllDirectories);
            var files = new StringBuilder();
            var mediatorFiles = new StringBuilder();
            foreach (string file in allfiles)
            {
                if (CheckFile(file))
                {
                    if (file.EndsWith("Mediator.cs"))
                    {
                        mediatorFiles.Append($"{file}\r\n");
                    }
                    else
                    {
                        files.Append($"{file}\r\n");
                    }

                }
            }
            SaveData("SystemSettings-AnotherFiles", files.ToString());
            SaveData("SystemSettings-Mediators", mediatorFiles.ToString());
        }
    }
}
