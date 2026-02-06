using Microsoft.Extensions.Logging;

namespace FtpWatcher
{
    public static class GitCommander
    {
        public static void GitInit(string srcAddress, string gitCommand, string branchName, ILogger logger)
        {
            logger.LogInformation("Try to create localRepo");

            var cloneAddress = srcAddress.Trim('\\').Split('\\')
                .SkipLast(1)
                .Aggregate((a, b) => a + "\\" + b) + "\\";

            if (!Directory.Exists(cloneAddress))
                Directory.CreateDirectory(cloneAddress);

            DisableSsl(cloneAddress, logger);
            Clone(cloneAddress, gitCommand, branchName, logger);
            Checkout(srcAddress, branchName, logger);
            var gitignorePath = srcAddress.Trim('\\') + "\\.gitignore";

            if (File.Exists(gitignorePath))
                File.Delete(gitignorePath);

            logger.LogInformation("Try to create gitIgnore");
            File.WriteAllText(gitignorePath, @"/TempPaths
/Temp
/uploadingfile.zip
/History.txt
/.vs
/DeletedFiles.txt
/Libraries/__pycache__/*
Results/**
/pabot_results/*
/venv/*
log.html
output.xml
report.html
.pabotsuitenames");

            GitAdd(srcAddress, logger);
            GitCommit(srcAddress, logger);
            GitPull(srcAddress, gitCommand, branchName, logger);
            UpdateGit(srcAddress, gitCommand, branchName, logger);
        }

        public static void UpdateGit(string srcAddress, string gitAddress, string branchName, ILogger logger)
        {
            GitAdd(srcAddress, logger);
            GitCommit(srcAddress, logger);
            GitPull(srcAddress, gitAddress, branchName, logger);
            GitPush(srcAddress, gitAddress, logger);
        }


        public static void GitAdd(string srcAddress, ILogger logger)
        {
            var gitCommand = string.Format("cd {0} && git add *", srcAddress);
            logger.LogInformation($"Try to exec command: {gitCommand}");
            Utils.ExecuteCommand(gitCommand, logger);
        }

        public static void GitCommit(string srcAddress, ILogger logger)
        {
            var gitCommand = string.Format("cd {0} & git commit -m \"{1}\"", srcAddress, $"Commit by service {DateTime.Now}");
            logger.LogInformation($"Try to exec command: {string.Format("cd {0} & git commit -m \"{1}\"", srcAddress, $"Commit by service {DateTime.Now}")}");
            Utils.ExecuteCommand(gitCommand, logger);
        }

        public static void GitPull(string srcAddress, string gitAddress, string branch, ILogger logger)
        {
            var gitCommand = string.Format("cd {0} & git pull {1} {2}", srcAddress, gitAddress, branch);
            logger.LogInformation($"Try to exec command: {string.Format("cd {0} & git pull {1} {2}", srcAddress, gitAddress, branch)}");
            Utils.ExecuteCommand(gitCommand, logger);
        }

        public static void GitPush(string srcAddress, string gitAddress, ILogger logger)
        {
            var gitCommand = string.Format("cd {0} & git push {1}", srcAddress, gitAddress);
            logger.LogInformation($"Try to exec command: {string.Format("cd {0} & git push {1}", srcAddress, "GitAddress")}");
            Utils.ExecuteCommand(gitCommand, logger);
        }

        public static void DisableSsl(string cloneAddress, ILogger logger)
        {
            var cloneCommand = string.Format("cd {0} & git config --global http.sslVerify \"false\"", cloneAddress);
            logger.LogInformation($"Try to exec command: {string.Format("cd {0} & git config --global http.sslVerify \"false\"", cloneAddress)}");
            Utils.ExecuteCommand(cloneCommand, logger);
        }

        public static void Clone(string cloneAddress, string gitAddress, string branchName, ILogger logger)
        {
            var cloneCommand = string.Format("cd {0} & git clone --single-branch --branch {1} {2}", cloneAddress, branchName, gitAddress);
            logger.LogInformation($"Try to exec command: {string.Format("cd {0} & git clone --single-branch --branch {1} {2}", cloneAddress, branchName, gitAddress)}");
            Utils.ExecuteCommand(cloneCommand, logger);
        }

        public static void Checkout(string srcAddress, string branchName, ILogger logger)
        {
            var command = string.Format("cd {0} & git checkout --track origin/{1}", srcAddress, branchName);
            logger.LogInformation($"Try to exec command: {string.Format("cd {0} & git checkout --track origin/{1}", srcAddress, branchName)}");
            Utils.ExecuteCommand(command, logger);

        }
    }
}
