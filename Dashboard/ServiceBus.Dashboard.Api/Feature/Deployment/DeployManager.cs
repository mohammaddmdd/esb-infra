using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.Dashboard.Api.Feature.InfraAppsettings;
using ServiceBus.Dashboard.Api.Feature.NodeControlManager.Service;
using ServiceBus.Dashboard.Api.Helpers;
using ServiceBus.Dashboard.Api.SharedModel.Feature.InfraAppSettings.Command;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Xml;
using System.Xml.Linq;

namespace ServiceBus.ApiGateway.Dashboard.Feature.Deployment
{
    public class DeployManager
    {
        const string SettingPattern = "Options\\[\"(.*?)\"\\]";// || .MediatorOptions\\[\"(.)+?\"\\]";  ".ApiOptions\\[\"(.)+?\"\\]"
        const string TransactionPattern = "Transaction<(.*?)>";
        const int MaxCommandLineLength = 7000;
        const string LineFeed = "\r\n";
        private readonly RealtimeCominucation realtimeCominucation;
        private readonly NexusServiceManager nexusServiceManager;
        private readonly InfraAppSettingsController infraAppSettingsController;
        private string solutionPath;
        private string solutionName;
        private Regex settingReg;
        private Regex transactionReg;
        private SolutionTypeEnum solutionType = SolutionTypeEnum.UnKnown;
        private string userName { get; set; } = string.Empty;
        public string ReceiverUsernameConsole;

        public string BuildLocation { get; set; }
        public string[] SourceLastProjects { get; set; } = new string[] { };
        public string[] DestLastProjects { get; set; } = new string[] { };
        public bool BuildResult { get; set; } = false;
        public string OutPut { get; set; } = string.Empty;
        public string InPut { get; set; } = string.Empty;
        public string SourceBranch { get; set; } = string.Empty;
        public string DestBranch { get; set; } = string.Empty;
        public string TempFolderPath { get; set; } = string.Empty;
        public string MediatorsFolderPath { get; set; } = string.Empty;
        public string PackagePath { get; set; } = string.Empty;
        public string GitUrl { get; set; } = string.Empty;

        private Dictionary<string, string> prevDestVersion = new Dictionary<string, string>();
        public List<string> IgnorePathMediator { get; set; } = new List<string>();
        public bool UseMsBuild { get; set; } = true;

        private string tempEOutput { get; set; } = string.Empty;
        private string tempOutput { get; set; } = string.Empty;

        public DeployManager()
        {
            settingReg = new Regex(SettingPattern, RegexOptions.Compiled);
            transactionReg = new Regex(TransactionPattern, RegexOptions.Compiled);
        }

        public DeployManager(
            DeploymentOption deploymentOption,
            RealtimeCominucation realtimeCominucation,
            NexusServiceManager nexusServiceManager,
            InfraAppSettingsController infraAppSettingsController)
        {
            BuildLocation = deploymentOption.BuildLocation;
            SolutionName = deploymentOption.SolutionName;
            MediatorsFolderPath = deploymentOption.MediatorsFolderPath;
            TempFolderPath = deploymentOption.TempFolderPath;
            GitUrl = deploymentOption.GitUrl;
            PackagePath = deploymentOption.PackagePath;
            UseMsBuild = deploymentOption.UseMsBuild;

            settingReg = new Regex(SettingPattern, RegexOptions.Compiled);
            transactionReg = new Regex(TransactionPattern, RegexOptions.Compiled);
            //BuildLocation = "C:\\Program Files (x86)\\Microsoft Visual Studio\\2019\\Enterprise\\MSBuild\\Current\\Bin";
            IgnorePathMediator = deploymentOption.IgnorePathMediator;
            this.realtimeCominucation = realtimeCominucation;
            this.nexusServiceManager = nexusServiceManager;
            this.infraAppSettingsController = infraAppSettingsController;
        }

        public void SetUserName(string userName)
        {
            SolutionName = string.Format(SolutionName, userName).Replace("\\\\", "\\");
            MediatorsFolderPath = string.Format(MediatorsFolderPath, userName).Replace("\\\\", "\\");
            TempFolderPath = string.Format(TempFolderPath, userName).Replace("\\\\", "\\");
        }


        public string SolutionPath
        {
            get
            {
                if (string.IsNullOrEmpty(solutionPath))
                    solutionPath = Path.GetDirectoryName(SolutionName);
                return solutionPath;
            }
        }
        public string SolutionName
        {
            get
            {
                return solutionName;
            }
            set
            {
                solutionPath = null;
                solutionName = value;
            }
        }

        public string UserName
        {
            get
            {
                return userName;
            }
            set
            {
                userName = value;
                SetUserName(value);
            }
        }

        public async Task<DeployBoolResult> Build(string[] selectedPrj, int cpuCount, bool withRestore)
        {
            DateTime dateTime = DateTime.Now;
            bool hasTransaction = false;
            if (!IsValidPaths())
            {
                return new DeployBoolResult(false, InPut, OutPut);
            }

            var isExcluded = IsExcluded(selectedPrj);

            if ((!isExcluded && IsLastProjectsEmpty()) || IsSolutionInvalid())
                return new DeployBoolResult(false, InPut, OutPut);

            if (!isExcluded)
            {
                foreach (var name in selectedPrj)
                {
                    if (CheckHasTransaction(SourceLastProjects, name).IsSuccess)
                    {
                        hasTransaction = true;
                        break;
                    }
                }
            }

            if (hasTransaction)
            {
                var applyResult = await ApplyAll(false, new ApplyAllModel(DestBranch, (int)ApplyAction.Build, cpuCount, withRestore));
                return applyResult;
            }
            else
            {
                foreach (var name in selectedPrj)
                {
                    if (!BuildMediator(name, cpuCount, withRestore))
                        return new DeployBoolResult(false, InPut, OutPut);
                }
                DeleteExtraFile();
                MediatorsNotBuilt(dateTime, selectedPrj);
                return new DeployBoolResult(true, InPut, OutPut);
            }
        }

        public async Task<DeployBoolResult> PushAll()
        {
            var tmpStr = string.Empty;
            try
            {
                OutPut += "Push All" + LineFeed;
                if (IsSolutionInvalid())
                    return new DeployBoolResult(false, InPut, OutPut);


                if (!BuildResult)
                {
                    OutPut += "Push Result :" + "Project has error or not build at all.";
                    return new DeployBoolResult(false, InPut, OutPut);
                }

                var isDestBranch = IsDestBranch();
                if (!isDestBranch.Data)
                    return isDestBranch;

                //if (string.IsNullOrEmpty(UserName))
                //    tmpStr =
                //        Command(SolutionPath, false, "git add * & git commit -m \"commit operation\" & git push", null);
                //else
                //    tmpStr =
                //        Command(SolutionPath, false, $@"git add * & git commit --author=""{UserName}"" -m ""commit operation"" & git push", null);

                if (string.IsNullOrEmpty(UserName))
                    tmpStr =
                        Command(SolutionPath, false, "git add * & git commit -m \"commit operation\" & git push", null);
                else
                    tmpStr =
                        Command(SolutionPath, false, $@"git add * & git config --local user.email ""{UserName}@dotin.ir"" & git config --local user.name ""{UserName}"" & git commit -m ""commit operation"" & git push", null);

                if (!HasError(tmpStr))
                {
                    OutPut += tmpStr;
                    return new DeployBoolResult(true, InPut, OutPut);
                }
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;

            }

            OutPut += tmpStr;
            return new DeployBoolResult(false, InPut, OutPut);

        }

        public async Task<DeployBoolResult> Version(string[] selectedProjects, bool isApplyAll)
        {
            var result = new DeployBoolResult();
            OutPut += "Update Version " + LineFeed;
            if (!isApplyAll && IsLastProjectsEmpty())
            {
                result.OutPut = OutPut;
                return result;
            }
            if (IsSolutionInvalid())
                return new DeployBoolResult(false, InPut, OutPut);


            var tmpStr = string.Empty;
            bool inProject = false;
            var version = GetVersionFromBranch(DestBranch);
            DeployResultString updateAssemblyResult = new DeployResultString();

            if (!version.IsSuccess)
            {
                OutPut += "Dest Branch does not have version" + LineFeed;
                version.Data = "1.0.0.0";
            }

            try
            {

                for (int i = 0; i < selectedProjects.Length; i++)
                {
                    var projName = selectedProjects[i];
                    if (string.IsNullOrEmpty(Path.GetDirectoryName(projName)))
                        projName = GetPrjFullPath(SourceLastProjects, projName);

                    if (!projName.Contains(SolutionPath))
                        projName = Path.Combine(SolutionPath, projName);

                    if (!File.Exists(projName))
                    {
                        OutPut += "Proj not Exist." + projName + LineFeed;
                        continue;
                    }

                    var fileName = Path.Combine(Path.GetDirectoryName(projName), @"\Properties\AssemblyInfo.cs");
                    if (!File.Exists(fileName))
                        inProject = true;

                    if (inProject)
                        updateAssemblyResult = SetProjectProperty(projName, version.Data, isApplyAll); //For Most Mediator is inProject
                    else
                        updateAssemblyResult = SetProjectAssemblyFile(projName, version.Data, isApplyAll);

                    if (!updateAssemblyResult.IsSuccess || HasError(tmpStr))
                    {
                        OutPut += tmpStr;
                        return new DeployBoolResult(false, InPut, OutPut);
                    }

                    if (updateAssemblyResult != null && updateAssemblyResult.IsSuccess && !string.IsNullOrEmpty(updateAssemblyResult.Data))
                        tmpStr += "Version : " + updateAssemblyResult.Data + " " + (i + 1).ToString() + "/" + selectedProjects.Length.ToString() + ":" + Path.GetFileName(projName) + LineFeed;
                    else
                        tmpStr += "Version : " + version.Data + " " + (i + 1).ToString() + "/" + selectedProjects.Length.ToString() + ":" + Path.GetFileName(projName) + LineFeed;

                }
                result.Data = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }
            OutPut += tmpStr;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }
        public async Task<DeployBoolResult> AppSetting(string[] selectedProjects, bool isApplyAll)
        {
            var result = new DeployBoolResult();
            OutPut += "AppSetting  " + LineFeed;
            if (IsLastProjectsEmpty())
            {
                result.OutPut = OutPut;
                return result;
            }

            var tmpStr = string.Empty;
            string appSettings = string.Empty;

            try
            {

                for (int i = 0; i < selectedProjects.Length; i++)
                {
                    var projName = selectedProjects[i];
                    if (string.IsNullOrEmpty(Path.GetDirectoryName(projName)))
                        projName = GetPrjFullPath(SourceLastProjects, projName);

                    if (!projName.Contains(SolutionPath))
                        projName = Path.Combine(SolutionPath, projName);

                    if (!File.Exists(projName))
                    {
                        OutPut += "Proj not Exist." + projName + LineFeed;
                        continue;
                    }

                    var appSettingTemp = GetSettings(projName, settingReg);
                    if (!string.IsNullOrEmpty(appSettingTemp))
                        appSettings += (string.IsNullOrEmpty(appSettings) ? "" : ",") + appSettingTemp;
                }
                result.Data = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }
            OutPut += tmpStr;
            OutPut += "AppSetting : " + LineFeed + string.Join(", ", appSettings.Split(',')) + LineFeed;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }

        public async Task<DeployBoolResult> AddToSolution(string[] selectedProjects)
        {
            var result = new DeployBoolResult();
            var tmpStr = string.Empty;
            try
            {
                OutPut += "Add Project To Solution" + LineFeed;

                var isExcluded = IsExcluded(selectedProjects);

                if ((!isExcluded && IsLastProjectsEmpty()) || IsSolutionInvalid())
                    return new DeployBoolResult(false, InPut, OutPut);
                List<string> addedInList = new List<string>();
                foreach (var name in selectedProjects)
                {
                    var tempProject = Path.Combine(SolutionPath, name);
                    if (!isExcluded)
                    {
                        //tempProject = "\"" + GetPrjFullPath(SourceLastProjects, name) + "\"";
                        tempProject = GetPrjFullPath(SourceLastProjects, name);
                    }

                    var destProjectPath = GetPrjDirectoryName(DestLastProjects, new FileInfo(name).Name);
                    if (!string.IsNullOrEmpty(destProjectPath) && destProjectPath != SolutionPath && Path.GetDirectoryName(tempProject) != destProjectPath)
                    {
                        OutPut += string.Format("Error Project {0} already exit in different Path {1}", name, destProjectPath);
                        return new DeployBoolResult(false, InPut, OutPut);
                    }

                    var destPrjFullPath = GetPrjFullPath(DestLastProjects, Path.GetFileName(name));
                    if (!string.IsNullOrEmpty(destPrjFullPath) && destPrjFullPath != SolutionPath && tempProject != destPrjFullPath)
                    {
                        OutPut += string.Format("Error Project {0} already exit in different Path {1}", name, destPrjFullPath);
                        return new DeployBoolResult(false, InPut, OutPut);
                    }

                    if (isExcluded)
                    {
                        var duplicatePrj = addedInList.FirstOrDefault(x => Path.GetFileName(x) == Path.GetFileName(name));
                        if (duplicatePrj != null)
                        {
                            OutPut += string.Format("Error Project {0} already exit in different Path {1}", name, duplicatePrj);
                            return new DeployBoolResult(false, InPut, OutPut);
                        }
                    }
                    addedInList.Add(name);
                }

                foreach (var name in selectedProjects)
                {
                    var tempProject = Path.Combine(SolutionPath, name);
                    if (!isExcluded)
                    {
                        //It is usefull when path has Blank
                        tempProject = "\"" + GetPrjFullPath(SourceLastProjects, name) + "\"";
                    }

                    tmpStr = Command(SolutionPath, false, $@"dotnet sln add {tempProject}", name);

                    if (HasError(tmpStr))
                    {
                        OutPut += tmpStr;
                        return new DeployBoolResult(false, InPut, OutPut);
                    }
                }
                result.Data = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }

            OutPut += tmpStr;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }

        private static bool IsExcluded(string[] selectedProjects)
        {
            var result = false;
            var firstFile = selectedProjects.FirstOrDefault();
            if (!string.IsNullOrEmpty(firstFile))
                result = new FileInfo(firstFile).Name != firstFile;
            return result;
        }

        public bool HasProjectsInDifferentPath(string[] selectedProjects)
        {
            var existInDifferentPath = new List<string>();
            var notExistInDifferentPath = new List<string>();
            if (IsLastProjectsEmpty())
                return false;

            foreach (var name in selectedProjects)
            {
                var destProjectPath = GetPrjDirectoryName(DestLastProjects, name);
                if (!string.IsNullOrEmpty(destProjectPath) && GetPrjDirectoryName(SourceLastProjects, name) != destProjectPath)
                    existInDifferentPath.Add(GetPrjFullPath(DestLastProjects, name));
                else
                    notExistInDifferentPath.Add(GetPrjFullPath(SourceLastProjects, name));

            }

            if (existInDifferentPath.Count > 0)
            {
                OutPut += "Already exist project in different path must be deleted from solution : " + LineFeed + string.Join(LineFeed, existInDifferentPath) + LineFeed;
                return true;
            }

            return false;
        }

        public async Task<DeployBoolResult> PasteProjects(string[] selectedProjects)
        {
            var result = new DeployBoolResult();
            var tmpStr = string.Empty;
            try
            {
                OutPut += "Paste Project" + LineFeed;
                if (IsSolutionInvalid())
                {
                    result.OutPut += OutPut;
                    return result;
                }

                var tempFolder = Path.Combine(GetTempFolderPath(), "Temp");


                if (IsLastProjectsEmpty())
                {
                    result.OutPut = OutPut;
                    return result;
                }


                if (HasProjectsInDifferentPath(selectedProjects))
                    RemoveProjectsInDifferentPath(selectedProjects);


                bool isEsb = Directory.Exists($@"{SolutionPath}\ServiceBus.ApiGateway.Core.Business");
                FillPrevDestVersion(selectedProjects);
                foreach (var name in selectedProjects)
                {
                    var tempProj = Path.Combine(tempFolder, Path.GetFileNameWithoutExtension(name));

                    tmpStr += Command(SolutionPath, false, $@"Xcopy {tempProj} {GetPrjDirectoryName(SourceLastProjects, name)} /E /H /C /I /Y",
                        name) + LineFeed;
                    if (isEsb)
                        tmpStr += Command(SolutionPath, false, $@"Xcopy  {tempFolder}\ServiceBus.ApiGateway.Core.Business {SolutionPath}\ServiceBus.ApiGateway.Core.Business /E /H /C /I /Y",
                        name) + LineFeed;

                    if (HasError(tmpStr))
                    {
                        OutPut += tmpStr;
                        return new DeployBoolResult(false, InPut, OutPut);
                    }
                }
                result.Data = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }

            OutPut += tmpStr;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }

        private void FillPrevDestVersion(string[] selectedProjects)
        {
            prevDestVersion.Clear();
            for (int i = 0; i < selectedProjects.Length; i++)
            {
                var projName = selectedProjects[i];
                if (string.IsNullOrEmpty(Path.GetDirectoryName(projName)))
                    projName = GetPrjFullPath(DestLastProjects, projName);

                if (!projName.Contains(SolutionPath))
                    projName = Path.Combine(SolutionPath, projName);

                if (!File.Exists(projName))
                {
                    OutPut += "Proj not Exist." + projName + LineFeed;
                    continue;
                }

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(projName);
                string[] nodes = new string[] { "AssemblyVersion" };//, "FileVersion" };
                foreach (var item in nodes)
                {
                    XmlNode node = xmlDoc.SelectSingleNode("Project/PropertyGroup/" + item);
                    if (node != null)
                    {
                        if (!prevDestVersion.ContainsKey(selectedProjects[i]))
                        {
                            prevDestVersion.Add(selectedProjects[i], node.InnerText);
                        }
                        else
                        {
                            prevDestVersion[selectedProjects[i]] = node.InnerText;
                        }
                    }
                }

            }

        }

        public async Task<DeployBoolResult> AllStep(string[] selectedProjects, bool isFromAll, int cpuCount, bool withRestore)
        {
            var result = new DeployBoolResult();
            ClearInOut();
            if (IsLastProjectsEmpty() || IsSolutionInvalid())
                return new DeployBoolResult(false, InPut, OutPut);

            var tempResult = (await GoToSource()).Data && (await CopyProjects(selectedProjects)).Data && (await GoToDest()).Data &&
                (await PasteProjects(selectedProjects)).Data && (await AddToSolution(selectedProjects)).Data && (await Version(selectedProjects, false)).Data &&
                (await AppSetting(selectedProjects, false)).Data;
            if (tempResult)
            {
                if ((await Build(selectedProjects, cpuCount, withRestore)).Data)
                    await PushAll();
            }

            result.Data = tempResult;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }


        #region Public
        public async Task<DeployArrayResult> GetBranches(string password)
        {
            var result = new DeployArrayResult();
            ClearInOut();
            if (IsSolutionInvalid())
            {

                var tempPath = new DirectoryInfo(SolutionPath).Parent.FullName;
                if (!Directory.Exists(tempPath))
                    Directory.CreateDirectory(tempPath);
                string tmpStr = string.Empty;

                //var tempUrl = GitUrl.Replace("https://", "");
                //if (string.IsNullOrEmpty(password))
                //    tempUrl = "https://" + UserName + "@" + tempUrl;
                //else
                //    tempUrl = "https://" + UserName + ":" + password + "@" + tempUrl;
                //tmpStr = Command(tempPath, false, $@"git clone {tempUrl}", null);


                if (string.IsNullOrEmpty(UserName))
                    tmpStr = Command(tempPath, false, $@"git clone {GitUrl}", null);
                else
                {
                    //var tempUrl = GitUrl.Replace("https://", "");
                    //tempUrl = "https://" + UserName + "@" + tempUrl;
                    //tmpStr = Command(tempPath, false, $@"git clone {tempUrl}", null);

                    if (string.IsNullOrEmpty(password))
                        return new DeployArrayResult() { OutPut = "Password is empty" };

                    //if (password.Contains("@"))
                    //    return new DeployArrayResult() { OutPut = "Password contains @" };

                    var tempUrl = GitUrl.Replace("https://", "");
                    password = HttpUtility.UrlEncode(password);
                    tempUrl = "https://" + UserName + ":" + password + "@" + tempUrl;
                    tmpStr = Command(tempPath, false, $@"git clone {tempUrl}", null);
                }

                OutPut += tmpStr;
                if (HasError(tmpStr))
                {
                    result.OutPut += OutPut;
                    return result;
                }

                if (IsSolutionInvalid())
                {
                    result.OutPut += OutPut;
                    return result;
                }
            }


            try
            {
                var tmpStr = Command(SolutionPath, false, "git fetch origin --prune & git branch -r", null);
                var branches = tmpStr.Split('\n').Select(p => p.Trim()).Where(p => !string.IsNullOrEmpty(p)).OrderBy(p => p).ToArray(); //tmpStr.Replace("origin/", "").Split('\n').Select(p => p.Trim()).ToArray();

                result.Data = branches;
                result.IsSuccess = true;
                OutPut = tmpStr;
            }
            catch (Exception ex)
            {
                OutPut += ex.Message;
            }
            if (!string.IsNullOrEmpty(password))
                InPut = InPut.Replace(password, "****");

            result.InPut = InPut;
            result.OutPut = OutPut;

            return result;
        }

        public async Task<DeployResultString> CleanGit()
        {
            var result = new DeployResultString();
            ClearInOut();
            if (IsSolutionInvalid())
            {
                result.OutPut += OutPut;
                return result;
            }

            var tmpStr = string.Empty;
            try
            {
                tmpStr = Command(SolutionPath, false, "git restore * & git clean -fd", null);
                result.Data = tmpStr;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }
            OutPut = tmpStr;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }

        public async Task<DeployArrayResult> GetUpdatedMediators()
        {
            var result = new DeployArrayResult();
            ClearInOut();

            if (IsSolutionInvalid())
            {
                result.OutPut += OutPut;
                return result;
            }

            try
            {
                string tmpStr = string.Empty;
                var solutionName = GetSolutionName();

                tmpStr = Command(SolutionPath, false, $@"git diff {SourceBranch}:{solutionName} {DestBranch}:{solutionName}", null);

                var addedProj = GetProjList(tmpStr, true);
                var projects = addedProj.Replace("\r", "").Split('\n');


                SourceLastProjects = projects;
                DestLastProjects = GetAllMediatorsInternal();
                result.IsSuccess = true;
                result.Data = projects.Select(x => Path.GetFileName(x)).ToArray();

            }
            catch (Exception ex)
            {
                OutPut += ex.Message;
            }
            result.InPut = InPut;
            result.OutPut = OutPut;

            return result;
        }

        public async Task<DeployArrayResult> GetAllMediators()
        {
            var result = new DeployArrayResult();
            ClearInOut();

            if (IsSolutionInvalid())
            {
                result.OutPut += OutPut;
                return result;
            }

            try
            {
                var projects = GetAllPrjSolution(SourceBranch).Where(x => MediatorCondition(x)).ToArray();

                SourceLastProjects = projects;
                DestLastProjects = GetAllMediatorsInternal();
                result.IsSuccess = true;
                result.Data = projects.Select(x => Path.GetFileName(x)).ToArray();

            }
            catch (Exception ex)
            {
                OutPut += ex.Message;
            }
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;

        }
        public async Task<DeployArrayResult> GetExcluded()
        {
            var result = new DeployArrayResult();
            ClearInOut();


            try
            {

                var gotToDestResult = await GoToDest();
                if (!gotToDestResult.Data)
                {
                    OutPut += "Cannot go to dest branch";
                    result.InPut = InPut;
                    result.OutPut = OutPut;
                    return result;
                }

                if (IsSolutionInvalid())
                {
                    result.OutPut += OutPut;
                    return result;
                }

                List<string> buildList = new List<string>();
                var projects = GetAllMediatorsInternal();
                if (projects?.Count() == 0)
                {
                    OutPut += "Solution is Empty or has error";
                    result.InPut = InPut;
                    result.OutPut = OutPut;
                    return result;
                }

                DestLastProjects = projects;
                projects = CheckForExist(projects);
                var notInSolution = CheckForExcluded(projects);

                result.IsSuccess = true;
                result.Data = notInSolution;
                SourceLastProjects = new string[] { };


            }
            catch (Exception ex)
            {
                OutPut += ex.Message;
            }
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;

        }

        public async Task<DeployBoolResult> ApplyAll(bool isApplyAllButton, ApplyAllModel applyAllModel)
        {
            //DeployResult result = new DeployResult();
            var firstTime = DateTime.Now;
            OutPut += "ApplyAll " + LineFeed;
            int addProjCountBatch = 50;
            var tmpStr = string.Empty;
            string appSettingTemp;
            string item;
            string appSettings = string.Empty;

            if (applyAllModel.Action == 0)
            {
                OutPut += "No action is defined.";
                return new DeployBoolResult(false, InPut, OutPut);
            }

            bool buildAnyWay = !isApplyAllButton || (isApplyAllButton && IsApplyAction(applyAllModel.Action, ApplyAction.Build));


            if (IsSolutionInvalid())
            {
                OutPut += OutPut;
                return new DeployBoolResult(false, InPut, OutPut);
            }


            int takeCount = int.MaxValue;
            //takeCount = 10;
            bool createSolution = true;
            string[] projects = {};
            try
            {
                var tempFolder = GetTempFolderPath();
                //if (buildAnyWay)
                if (buildAnyWay && createSolution)
                {
                    if (!CreateEmptySln())
                        return new DeployBoolResult(false, InPut, OutPut);
                }

                if (buildAnyWay && !IsValidPaths())
                {
                    return new DeployBoolResult(false, InPut, OutPut);
                }

                if (isApplyAllButton)
                {
                    var gotToDestResult = await GoToDest();
                    if (!gotToDestResult.Data)
                    {
                        OutPut += "Cannot go to dest branch";
                        return new DeployBoolResult(false, InPut, OutPut);
                    }
                }

                if (createSolution)
                {
                    List<string> buildList = new List<string>();
                    projects = GetAllMediatorsInternal();
                    projects = projects.Take(takeCount).ToArray();
                    projects = CheckForExist(projects);

                    var notInSolution = CheckForExcluded(projects);


                    DestLastProjects = projects;

                    if (isApplyAllButton && IsApplyAction(applyAllModel.Action, ApplyAction.Version))
                    {
                        if (!(await Version(projects, isApplyAllButton)).Data)
                            return new DeployBoolResult(false, InPut, OutPut);
                    }

                    var maxCommandLine = false;
                    for (int i = 0; i < projects.Length; i++)
                    {
                        item = Path.Combine(SolutionPath, projects[i]);

                        if (isApplyAllButton && IsApplyAction(applyAllModel.Action, ApplyAction.Settings))
                        {
                            appSettingTemp = GetSettings(item, settingReg);
                            if (!string.IsNullOrEmpty(appSettingTemp))
                                appSettings += (string.IsNullOrEmpty(appSettings) ? "" : ", ") + appSettingTemp;
                        }

                        if (buildAnyWay)
                        {
                            if ((string.Join(" ", buildList).Length + item.Length) > MaxCommandLineLength)
                                maxCommandLine = true;
                            else if (!IsExistMediatorDll(projects[i]))
                                buildList.Add(item);

                            if (buildList.Count() != 0 && ( maxCommandLine || ((buildList.Count % addProjCountBatch) == 0) || (i == (projects.Length - 1))))
                            {
                                try
                                {
                                    var tempProjects = string.Join(" ", buildList);
                                    tmpStr = Command(tempFolder, false, $@"dotnet  sln add {tempProjects}", null) + LineFeed;
                                    if (!tmpStr.Contains("added to the solution", StringComparison.OrdinalIgnoreCase))
                                        throw new Exception("Error in Adding projects to solution" + LineFeed + tempProjects);
                                    OutPut += buildList.Count.ToString().Trim() + "/" + projects.Length.ToString().Trim() + LineFeed;
                                    buildList.Clear();
                                    if (maxCommandLine && !IsExistMediatorDll(projects[i]))
                                    {
                                        buildList.Add(item);
                                    }
                                    maxCommandLine = false;

                                }
                                catch (Exception ex)
                                {
                                    OutPut += "Exception in add project : " + ex.Message + LineFeed;
                                    break;
                                }
                            }
                        }
                    }

                    if (isApplyAllButton && IsApplyAction(applyAllModel.Action, ApplyAction.Settings) && !string.IsNullOrEmpty(appSettings))
                        OutPut += "AppSetting : " + LineFeed + string.Join(", ", appSettings.Split(',').Distinct().Where(x => !string.IsNullOrEmpty(x.Trim()))) + LineFeed;

                    OutPut += "Pre Apply All Time:" + DateTime.Now.Subtract(firstTime).TotalSeconds + LineFeed;
                }

                var secondTime = DateTime.Now;
                if (buildAnyWay)
                {
                    var tempSln = Path.Combine(tempFolder, "EsbEmpty0.sln");

                    //TODO: If you want to restore with dotnet uncomment and use false param build param
                    //if (isApplyAllButton && IsApplyAction(applyAllModel.Action, ApplyAction.Build) && withRestore)
                    //{
                    //    var restoreTime = DateTime.Now;
                    //    var restoreStr = Command(tempFolder, false, $@"dotnet restore --packages {GetPackagePath()}", null);
                    //    if (HasError(restoreStr))
                    //    {
                    //        OutPut += restoreStr;
                    //        OutPut += "Restore Time:" + DateTime.Now.Subtract(restoreTime).TotalSeconds + LineFeed;
                    //        return new DeployBoolResult(false, InPut, OutPut);
                    //    }
                    //    OutPut += "Restore Time:" + DateTime.Now.Subtract(restoreTime).TotalSeconds + LineFeed;
                    //}
                    if (UseMsBuild)
                    {
                        if (applyAllModel.WithRestore)
                        {
                            var tmpStrRestore = Command(Path.GetDirectoryName(tempSln), false, string.Format("dotnet restore -s {0}", PackagePath), null);
                            if (HasError(tmpStrRestore))
                            {
                                OutPut += tmpStrRestore + LineFeed;
                                return new DeployBoolResult(false, InPut, OutPut);
                            }
                            applyAllModel.WithRestore = false;
                        }

                        tmpStr = Command(BuildLocation, true, GetBuildText(applyAllModel.CpuCount, applyAllModel.WithRestore) + tempSln, null);
                    }
                    else
                    {
                        tmpStr = Command(Path.GetDirectoryName(tempSln), false, string.Format("dotnet build --configuration Release --output {0} --source {1} {2}", MediatorsFolderPath, PackagePath, !applyAllModel.WithRestore ? "--no-restore" : ""), null);
                    }

                    BuildResult = IsBuildTrue(tmpStr);
                    if (!BuildResult)
                        OutPut += tmpStr + LineFeed;
                    else
                        OutPut += tmpStr.Substring(tmpStr.IndexOf("Time Elapsed")).Split('\n').First();

                    OutPut += "Build Result :" + BuildResult.ToString() + LineFeed;
                    OutPut += "Build Time:" + DateTime.Now.Subtract(secondTime).TotalSeconds + LineFeed;
                    DeleteExtraFile();
                    MediatorsNotBuilt(firstTime, projects);
                }
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
                OutPut += tmpStr;
            }

            return new DeployBoolResult(buildAnyWay ? BuildResult : true, InPut, OutPut);
        }

        private bool IsExistMediatorDll(string fileName)
        {
            string mediatorFileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);

            string fullPath = Path.Combine(MediatorsFolderPath, mediatorFileNameWithoutExtension + ".dll");
            return File.Exists(fullPath);
        }

        private static bool IsBuildTrue(string tmpStr)
        {
            return !string.IsNullOrEmpty(tmpStr) && (tmpStr.Contains(" 0 Error(s)") || tmpStr.Contains("Build Result:True"));
        }

        private string GetBuildText(int cpuCount, bool withRestore)
        {
            //" -m:{2} -p:Configuration=Release;OutDir={0};RestorePackagesPath={1} -restore:True "
            string result = " -m";
            if (cpuCount > 0)
                result += string.Format(":{0}", cpuCount);
            //result += string.Format(" -p:Configuration=Release;OutDir={0}", MediatorsFolderPath);
            result += string.Format(" -t:build -p:Configuration=Release;OutDir={0}", MediatorsFolderPath);
            if (withRestore)
                result += string.Format(";RestorePackagesPath={0} -restore:True", GetPackagePath());
            else
                result += string.Format(";RestorePackagesPath={0} -restore:False", GetPackagePath());
            result += " ";
            return result;
        }

        private bool CreateEmptySln()
        {
            var result = false;
            try
            {
                var currentDirectory = GetTempFolderPath();
                var esbEmpty0 = Path.Combine(GetTempFolderPath(), "EsbEmpty0.sln");
                if (File.Exists(esbEmpty0))
                    File.Delete(esbEmpty0);

                StreamWriter writer = new StreamWriter(esbEmpty0);
                writer.Write(GetEmpySln());
                writer.Close();
                result = true;
            }
            catch (Exception ex)
            {
                OutPut += ex.Message;
            }
            return result;
        }

        private string GetEmpySln()
        {
            return
                @" 
                    Microsoft Visual Studio Solution File, Format Version 12.00
                    # Visual Studio Version 17
                    VisualStudioVersion = 17.0.31919.166
                    MinimumVisualStudioVersion = 10.0.40219.1
                    Global
	                    GlobalSection(SolutionProperties) = preSolution
		                    HideSolutionNode = FALSE
	                    EndGlobalSection
	                    GlobalSection(ExtensibilityGlobals) = postSolution
		                    SolutionGuid = {BB1AC69E-169F-41F6-9A75-5AA38BFBC483}
	                    EndGlobalSection
                    EndGlobal
                ";
        }

        public async Task<DeployBoolResult> GoToDest()
        {
            var result = new DeployBoolResult();
            var tmpStr = string.Empty;
            try
            {
                OutPut += "Go To Dest Branch" + LineFeed;
                if (IsSolutionInvalid())
                {
                    result.OutPut += OutPut;
                    return result;
                }

                tmpStr = Command(SolutionPath, false, $@"git switch {DestBranch.Replace("origin/", "")}", null);
                if (HasError(tmpStr))
                {
                    OutPut += tmpStr;
                    return new DeployBoolResult(false, InPut, OutPut);
                }

                tmpStr = Command(SolutionPath, false, $@"git fetch & git pull", null);

                if (!HasError(tmpStr))
                    result.Data = true;

                if (IsSolutionInvalid())
                {
                    result.OutPut += OutPut;
                    result.Data = false;
                }
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }

            OutPut += tmpStr;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;

        }

        public async Task<DeployBoolResult> CopyProjects(string[] selectedProjects)
        {
            var transactionClass = new DeployResultString();
            var tmpStr = string.Empty;
            var result = new DeployBoolResult();
            try
            {
                OutPut += "Copy Project" + LineFeed;
                var tempFolder = Path.Combine(GetTempFolderPath(), "Temp");

                if (IsLastProjectsEmpty() || IsSolutionInvalid())
                    return new DeployBoolResult(false, InPut, OutPut);

                if (!Directory.Exists(tempFolder))
                    Directory.CreateDirectory("Temp");
                else
                {
                    DirectoryInfo directory = new DirectoryInfo(tempFolder);
                    directory.Delete(true);
                    Directory.CreateDirectory("Temp");
                }

                var exludeFile = Path.Combine(GetTempFolderPath(), "excludelist.dat");
                if (!CreateExcludeFile(exludeFile))
                    return new DeployBoolResult(false, InPut, OutPut);


                bool isEsb = Directory.Exists($@"{SolutionPath}\ServiceBus.ApiGateway.Core.Business");

                foreach (var name in selectedProjects)
                {
                    if (!File.Exists(GetPrjFullPath(SourceLastProjects, name)))
                    {
                        OutPut += "Project does not exist." + LineFeed;
                        return new DeployBoolResult(false, InPut, OutPut);
                    }

                    var tempProj = Path.Combine(tempFolder, Path.GetFileNameWithoutExtension(name));

                    var tmptTransactionClass = CheckHasTransaction(SourceLastProjects, name);
                    if (tmptTransactionClass.IsSuccess && !string.IsNullOrEmpty(tmptTransactionClass.Data))
                    {
                        transactionClass.IsSuccess = true;
                        transactionClass.Data += (string.IsNullOrEmpty(transactionClass.Data) ? "" : ",") + tmptTransactionClass.Data;
                    }

                    tmpStr += Command(SolutionPath, false, $@"Xcopy {GetPrjDirectoryName(SourceLastProjects, name)} {tempProj} /E /H /C /I /Y /EXCLUDE:{exludeFile}",
                        name);
                    if (HasError(tmpStr))
                    {
                        OutPut += tmpStr;
                        return new DeployBoolResult(false, InPut, OutPut);
                    }

                }

                if (transactionClass.IsSuccess)
                {
                    var classes = (transactionClass.Data).Split(',').Distinct().Where(x => !string.IsNullOrEmpty(x.Trim()));
                    foreach (var item in classes)
                    {
                        tmpStr += Command(SolutionPath, false, $@"Xcopy {SolutionPath}\ServiceBus.ApiGateway.Core.Business\TransactionModels\{item}.cs {tempFolder}\ServiceBus.ApiGateway.Core.Business\TransactionModels\* /E /H /C /I /Y",
                            null);
                    }
                    if (isEsb)
                    {
                        tmpStr += Command(SolutionPath, false, $@"Xcopy {SolutionPath}\ServiceBus.ApiGateway.Core.Business\Enums\TransactionKind.cs {tempFolder}\ServiceBus.ApiGateway.Core.Business\Enums\* /E /H /C /I /Y",
                            null);
                    }

                    if (HasError(tmpStr))
                    {
                        OutPut += tmpStr;
                        return new DeployBoolResult(false, InPut, OutPut);
                    }
                }
                result.Data = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }

            OutPut += tmpStr;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }


        public async Task<DeployBoolResult> GoToSource()
        {
            var result = new DeployBoolResult();
            var tmpStr = string.Empty;
            try
            {
                OutPut += "Go To Source Branch" + LineFeed;
                if (IsSolutionInvalid())
                {
                    result.OutPut += OutPut;
                    return result;
                }

                tmpStr = Command(SolutionPath, false, $@"git switch {SourceBranch.Replace("origin/", "")}", null);
                if (HasError(tmpStr))
                {
                    OutPut += tmpStr;
                    return new DeployBoolResult(false, InPut, OutPut);
                }

                tmpStr = Command(SolutionPath, false, $@"git fetch & git pull", null);

                if (!HasError(tmpStr))
                    result.Data = true;

                if (IsSolutionInvalid())
                {
                    result.OutPut += OutPut;
                    result.Data = false;
                }
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }
            OutPut += tmpStr;
            result.InPut = InPut;
            result.OutPut = OutPut;
            return result;
        }

        public DeployResultString GetCurrentBranch()
        {
            DeployResultString result = new DeployResultString();
            var tmpStr = string.Empty;
            try
            {
                tmpStr = Command(SolutionPath, false, "git status", null);
                if (!HasError(tmpStr))
                {
                    var currentBranch = tmpStr.Split('\n').Where(x => x.Contains("On branch")).FirstOrDefault();
                    if (!string.IsNullOrEmpty(currentBranch))
                    {
                        result.IsSuccess = true;
                        result.Data = currentBranch.Replace("On branch", "").Trim();
                    }
                }
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
                result.Data = tmpStr;
            }
            return result;
        }

        public string[] GetAllMediatorsInternal()
        {
            return GetAllPrjSolution(DestBranch).Where(x => MediatorCondition(x)).ToArray();
        }


        #endregion


        #region Private 

        private string GetTempFolderPath()
        {
            if (!Directory.Exists(TempFolderPath))
                Directory.CreateDirectory(TempFolderPath);
            return TempFolderPath;
        }

        private bool HasError(string str)
        {
            return str.IndexOf(" error ", 0, StringComparison.OrdinalIgnoreCase) >= 0 || str.IndexOf("error:", 0, StringComparison.OrdinalIgnoreCase) >= 0
                || str.IndexOf("fatal:", 0, StringComparison.OrdinalIgnoreCase) >= 0
                ;
        }
        private bool IsVersionValid(string version)
        {
            if (string.IsNullOrEmpty(version))
                return true;
            var versionList = version.Split('.');
            if (versionList.Length != 4) return false;
            for (int i = 0; i < 4; i++)
            {
                if (!int.TryParse(versionList[i], out int _))
                    return false;
            }

            return true;
        }
        private bool IsApplyAction(int applyAction, ApplyAction action)
        {
            return ((applyAction & (int)action) == (int)action);
        }

        private void DeleteExtraFile()
        {
            var dir = new DirectoryInfo(MediatorsFolderPath);
            var version = GetVersionFromBranch(DestBranch);
            var fileVersion = "1.0.0.0";
            if (version?.IsSuccess == true)
            {
                fileVersion = version.Data;
            }


            dir.EnumerateFiles("*").
                Where(s => !s.Name.Contains("Mediator.") || !s.Name.Contains(".dll") ||
                    FileVersionInfo.GetVersionInfo(s.FullName).FileVersion != fileVersion).
                ToList().
                ForEach(s => s.Delete());

            dir.EnumerateDirectories()
               .ToList()
               .ForEach(d =>
               {
                   d.EnumerateFiles("*").ToList().ForEach(f => f.Delete()); 
                   d.Delete(); 
               });
        }

        private string GetPrjFullPath(string[] lastProjects, string name)
        {
            //return Path.Combine(SolutionPath, lastProjects.Where(x => x.Contains(name)).FirstOrDefault());
            var lastProject = lastProjects.Where(x => x.ToLower().Contains(name.ToLower())).FirstOrDefault();
            if (lastProject != null)
                return Path.Combine(SolutionPath, lastProject);
            return SolutionPath;

        }

        private string GetPrjDirectoryName(string[] lastProjects, string name)
        {
            var prjFullPath = GetPrjFullPath(lastProjects, name);
            if (prjFullPath == null || prjFullPath == SolutionPath)
            {
                return SolutionPath;
            }
            return Path.GetDirectoryName(GetPrjFullPath(lastProjects, name));
        }

        private bool BuildMediator(string name, int cpuCount, bool withRestore)
        {
            try
            {
                OutPut += "Build project." + LineFeed;
                if (!IsValidPaths())
                {
                    return false;
                }

                string tmpStr = string.Empty;

                var projectPath = GetPrjDirectoryName(SourceLastProjects, name);
                if (IsExcluded(new string[] { name }))
                    projectPath = Path.GetDirectoryName(Path.Combine(SolutionPath, name));

                if (UseMsBuild)
                {
                    if (withRestore)
                    {
                        var tmpStrRestore = Command(projectPath, false, string.Format("dotnet restore -s {0}", PackagePath), null);
                        if (HasError(tmpStrRestore))
                        {
                            OutPut += tmpStrRestore + LineFeed;
                            return false;
                        }
                        withRestore = false;
                    }
                    tmpStr = Command(BuildLocation, true, GetBuildText(cpuCount, withRestore) + projectPath, null);
                }
                else
                {
                    tmpStr = Command(projectPath, false, string.Format("dotnet build --configuration Release --output {0} --source {1} {2}", MediatorsFolderPath, PackagePath, !withRestore ? "--no-restore" : ""), null);
                }

                BuildResult = IsBuildTrue(tmpStr);

                if (!BuildResult)
                    OutPut += tmpStr + LineFeed;

                OutPut += "Build Result :" + BuildResult.ToString() + LineFeed;
                OutPut += tmpStr.Split('\n').Where(x => x.Contains("Time Elapsed")).FirstOrDefault();


            }
            catch (Exception ex)
            {
                OutPut += "Exception : " + LineFeed + ex.Message;
            }

            return BuildResult;
        }

        private string GetPackagePath()
        {
            //return Path.Combine(new DirectoryInfo(MediatorsFolderPath).Root.Name, "Packages");
            return PackagePath;
        }

        private string Cmd(string name, string param)
        {
            InPut += param + LineFeed;
            string result = string.Empty;
            string err = string.Empty;
            try
            {
                using (Process pProcess = new Process())
                {
                    pProcess.ErrorDataReceived += PProcess_ErrorDataReceived;
                    pProcess.OutputDataReceived += PProcess_OutputDataReceived;

                    pProcess.StartInfo.FileName = name;
                    pProcess.StartInfo.Arguments = param;
                    pProcess.StartInfo.UseShellExecute = false;
                    pProcess.StartInfo.RedirectStandardOutput = true;

                    pProcess.StartInfo.RedirectStandardError = true;

                    pProcess.StartInfo.ErrorDialog = true;

                    pProcess.StartInfo.WindowStyle = System.Diagnostics.ProcessWindowStyle.Hidden;
                    pProcess.StartInfo.CreateNoWindow = true; //not diplay a windows
                    pProcess.EnableRaisingEvents = true;
                    tempEOutput = string.Empty;
                    tempOutput = string.Empty;
                    var processResult = pProcess.Start();
                    pProcess.BeginOutputReadLine();
                    pProcess.BeginErrorReadLine();
                    pProcess.WaitForExit();
                    //result = pProcess.StandardOutput.ReadToEnd(); //The output result
                    //err = pProcess.StandardError.ReadToEnd();
                }

            }
            catch (Exception ex)
            {
                result = ex.Message;
            }

            return result + tempOutput + LineFeed + tempEOutput; //+ err;
        }

        private void PProcess_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            using (AutoResetEvent errorWaitHandle = new AutoResetEvent(false))
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    AddLogToConsole(e.Data);
                    tempOutput += e.Data + LineFeed;
                }
            }
        }

        private void PProcess_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            using (AutoResetEvent errorWaitHandle = new AutoResetEvent(false))
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    AddLogToConsole(e.Data);
                    tempEOutput += e.Data + LineFeed;
                }
            }
        }


        private void PProcessCmd2_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            using (AutoResetEvent errorWaitHandle = new AutoResetEvent(false))
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    AddLogToConsole(e.Data);
                }
            }
        }

        private void PProcessCmd2_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            using (AutoResetEvent errorWaitHandle = new AutoResetEvent(false))
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    AddLogToConsole(e.Data);
                }
            }
        }


        public string Shell(string location, string command)
        {
            InPut += command + LineFeed;
            string output = "";
            //using (PowerShell powerShell = PowerShell.Create())
            //{
            //    if (!string.IsNullOrEmpty(location))
            //        powerShell.AddScript("cd \"" + location + "\" \n");
            //    foreach (var item in command.Split('&'))
            //        powerShell.AddScript(item);

            //    Collection<PSObject> PSOutput = powerShell.Invoke();

            //    StringBuilder stringBuilder = new StringBuilder();
            //    foreach (PSObject pSObject in PSOutput)
            //        stringBuilder.AppendLine(pSObject.ToString());

            //    if (powerShell.HadErrors && string.IsNullOrEmpty(stringBuilder.ToString().Trim()))
            //    {
            //        stringBuilder.AppendLine("*** Info ***");
            //        foreach (var pSObject in powerShell.Streams.Error)
            //            stringBuilder.AppendLine(pSObject.ToString());
            //    }

            //    output = stringBuilder.ToString();
            //}

            return output;
        }

        private string GetSolutionName()
        {
            string result = string.Empty;
            if (!string.IsNullOrEmpty(SolutionName))
            {
                var fileName = Path.GetFileNameWithoutExtension(SolutionName);
                var dirName = Path.GetDirectoryName(SolutionName);
                if (File.Exists(Path.Combine(dirName, fileName + ".slnx")))
                {
                    result = fileName + ".slnx";
                }
                else
                if (File.Exists(Path.Combine(dirName, fileName + ".sln")))
                {
                    result = fileName + ".sln";
                }
            }
            return result;
        }

        public bool MediatorCondition(string x)
        {
            x = x.ToLower();
            if (IgnorePathMediator != null && IgnorePathMediator.Count > 0)
                return x.Contains("mediator.") && !x.Contains("tests") && !x.Contains("test\\") && !IgnorePathMediator.Any(m => x.Contains(m.ToLower()));
            else
                return x.Contains("mediator.") && !x.Contains("tests") && !x.Contains("test\\");

        }

        private string[] CheckForExist(string[] projects)
        {
            List<string> result = new List<string>();
            List<string> notFound = new List<string>();
            string fileName;
            foreach (var item in projects)
            {
                fileName = Path.Combine(SolutionPath, item);
                if (!File.Exists(fileName))
                {
                    notFound.Add(fileName);
                    continue;
                }
                result.Add(item);
            }
            if (notFound.Count > 0)
                OutPut += "Not Found : " + notFound.Count.ToString() + LineFeed + string.Join(LineFeed, notFound.ToArray()) + LineFeed;

            return result.ToArray();

        }

        private string[] CheckForExcluded(string[] projects)
        {
            List<string> result = new List<string>();
            List<string> notFound = new List<string>();
            string fileName;
            var projectsInPath = Directory.GetFiles(SolutionPath, "Mediator*.csproj", SearchOption.AllDirectories);
            foreach (var item in projectsInPath)
            {
                fileName = item.Replace(SolutionPath, "").TrimStart('\\').ToLower();
                if (MediatorCondition(fileName) && !projects.Any(x => x.ToLower() == fileName))// Contains(fileName))
                    notFound.Add(fileName);
            }

            if (notFound.Count() > 0)
                OutPut += "Not Found In Solution: " + notFound.Count.ToString() + LineFeed + string.Join(LineFeed, notFound.ToArray()) + LineFeed;

            return notFound.ToArray();

        }

        public string[] GetFileName(string[] projects)
        {
            return projects.Select(x => Path.GetFileName(x)).Where(x => !string.IsNullOrEmpty(x)).ToArray();
        }


        public string[] GetAllPrjSolution(string branchPath)
        {
            var tmpStr = string.Empty;
            string[] projects = { };
            try
            {
                var solutionName = Path.GetFileNameWithoutExtension(SolutionName);
                var solutionPath = Path.GetDirectoryName(SolutionName);
                var slnName = SolutionName;
                if (solutionType == SolutionTypeEnum.Slnx)
                {
                    slnName = Path.Combine(solutionPath, solutionName + ".slnx");
                }
                else
                if (solutionType == SolutionTypeEnum.Sln)
                {
                    slnName = Path.Combine(solutionPath, solutionName + ".sln");
                }

                tmpStr = File.ReadAllText(slnName);
                var addedProj = GetProjList(tmpStr, false);
                projects = addedProj.Replace("\r", "").Split('\n');
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
                OutPut += tmpStr;
            }
            return projects;
        }

        private (string, string) ProcessLine(string line)
        {
            (string line, string version) result = ProcessLinePart(line, "[assembly: AssemblyVersion(\"", 4, "");
            result = ProcessLinePart(line, "[assembly: AssemblyFileVersion(\"", 4, "");
            return result;
        }

        private (string, string) ProcessLinePart(string line, string part, int incParamNum = 0, string versionStr = "")
        {
            string newVersion = "";
            int spos = line.IndexOf(part);
            if (spos >= 0 && line.IndexOf("//") < 0 && line.IndexOf("/*") < 0 && line.IndexOf("*/") < 0)
            {
                spos += part.Length;
                int epos = line.IndexOf('"', spos);
                string oldVersion = line.Substring(spos, epos - spos);
                bool performChange = false;

                if (incParamNum > 0)
                {
                    string[] nums = oldVersion.Split('.');
                    if (nums.Length >= incParamNum && nums[incParamNum - 1] != "*")
                    {
                        Int64 val = Int64.Parse(nums[incParamNum - 1]);
                        val++;
                        nums[incParamNum - 1] = val.ToString();
                        newVersion = nums[0];
                        for (int i = 1; i < nums.Length; i++)
                        {
                            newVersion += "." + nums[i];
                        }
                        performChange = true;
                    }
                }

                else if (versionStr != null)
                {
                    newVersion = versionStr;
                    performChange = true;
                }

                if (performChange)
                {
                    StringBuilder str = new StringBuilder(line);
                    str.Remove(spos, epos - spos);
                    str.Insert(spos, newVersion);
                    line = str.ToString();
                    OutPut += line + LineFeed;
                }
            }
            return (line, newVersion);
        }

        private string Command(string path, bool isBuild, string param, string name)
        {
            string tmpStr;
            //PowerShell 
            //var usePowerShell = IsPowerShell && (string.IsNullOrEmpty(name) || (!string.IsNullOrEmpty(name) && !exceptProjects.Contains(name)));
            //if (usePowerShell)
            //{
            //    if (isBuild)
            //        tmpStr = Shell(path, ".\\msbuild " + param);
            //    else
            //        tmpStr = Shell(path, param);
            //}
            //else
            //{ 
            //}
            if (isBuild)
            {
                //tmpStr = Cmd(path + "\\msbuild.exe", $@" {param}");
                tmpStr = Cmd2(path + "\\msbuild.exe", $@" {param}");
            }
            else
                tmpStr = Cmd("cmd.exe", $@"/C {Path.GetPathRoot(path).Replace("\\", "")} & cd {path} & {param}");

            tmpStr = tmpStr
                .Replace("fatal: A specified logon session does not exist. It may already have been terminated", "warning: A specified logon session does not exist. It may already have been terminated")
                .Replace("fatal: Failed to write item to store", "warning: Failed to write item to store");

            return tmpStr;
        }

        private string Cmd2(string name, string param)
        {
            InPut += param + LineFeed;
            ProcessStartInfo procStartInfo = new ProcessStartInfo(name, param);



            // The following commands are needed to redirect the standard output. 
            //This means that it will be redirected to the Process.StandardOutput StreamReader.
            procStartInfo.RedirectStandardOutput = true;
            procStartInfo.UseShellExecute = false;
            // Do not create the black window.
            procStartInfo.CreateNoWindow = true;
            // Now we create a process, assign its ProcessStartInfo and start it
            Process proc = new Process();
            proc.ErrorDataReceived += PProcessCmd2_ErrorDataReceived;
            proc.OutputDataReceived += PProcessCmd2_OutputDataReceived;
            proc.StartInfo = procStartInfo;
            proc.Start();

            // Get the output into a string
            string result = proc.StandardOutput.ReadToEnd();

            // Display the command output.
            //Console.WriteLine(result);
            return result;
        }

        private string GetProjList(string Content, bool IsAddedProj)
        {
            List<string> projects = new List<string>();
            var addBeforePattern = "\\+Project\\(\"\\{[\\w-]*\\}\"\\) = \"([\\w _]*.*)\", \"(.*\\.(cs|vcx|vb)proj)\"";

            if (solutionType == SolutionTypeEnum.Slnx)
            {
                projects = GetProjectPathsFromXml(Content);
            }
            else
            if (solutionType == SolutionTypeEnum.Sln)
            {
                var pattern = "Project\\(\"\\{[\\w-]*\\}\"\\) = \"([\\w _]*.*)\", \"(.*\\.(cs|vcx|vb)proj)\"";
                if (IsAddedProj)
                    pattern = "\\-Project\\(\"\\{[\\w-]*\\}\"\\) = \"([\\w _]*.*)\", \"(.*\\.(cs|vcx|vb)proj)\"";

                Regex projReg = new Regex(
                    pattern
                    , RegexOptions.Compiled);

                var matches = projReg.Matches(Content).Cast<Match>();

                projects = matches.Select(x => x.Groups[2].Value).OrderBy(x => Path.GetFileName(x)).ToList();
            }

            if (projects?.Count == 0)
            {
                OutPut += "Error in reading solution project count = 0" + LineFeed;
                return string.Empty;

            }

            List<string> projectsAddedBefore = new List<string>();
            if (IsAddedProj)
            {
                Regex projRegTmp = new Regex(
                                addBeforePattern
                                , RegexOptions.Compiled);

                var matchesTmp = projRegTmp.Matches(Content).Cast<Match>();
                projectsAddedBefore = matchesTmp.Select(x => x.Groups[2].Value).ToList();
                for (int i = 0; i < projectsAddedBefore.Count; ++i)
                    projectsAddedBefore[i] = Path.Combine(SolutionPath, projectsAddedBefore[i]);
            }


            StringBuilder stringBuilder = new StringBuilder();
            foreach (var item in projects)
            {

                if (IsAddedProj)
                {
                    if (!projectsAddedBefore.Contains(item))
                        stringBuilder.AppendLine(item);
                }
                else
                    stringBuilder.AppendLine(item);
            }
            var result = stringBuilder.ToString();

            return result;
        }

        public void ClearInOut()
        {
            InPut = "";
            OutPut = "";
        }

        private DeployResultString CheckHasTransaction(string[] lastProjects, string name)
        {
            return GetTransactionClass(solutionPath, GetPrjDirectoryName(lastProjects, name), transactionReg);
        }

        private bool CreateExcludeFile(string exludeFile)
        {
            var result = false;
            try
            {
                if (File.Exists(exludeFile))
                    File.Delete(exludeFile);

                StreamWriter writer = new StreamWriter(exludeFile);
                writer.WriteLine("obj");
                writer.WriteLine("bin");
                writer.Close();
                result = true;
            }
            catch (Exception ex)
            {
                OutPut += ex.Message;
            }
            return result;
        }

        private static DeployResultString GetTransactionClass(string solutionPath, string projPath, Regex transactionReg)
        {
            DeployResultString result = new DeployResultString();
            var files = Directory.GetFiles(projPath, "*.cs", SearchOption.AllDirectories).Where(x => !x.Contains("\\obj\\"));

            foreach (var item in files)
            {
                var file = new FileInfo(item);
                if (file != null && file.Exists)
                {
                    var content = File.ReadAllText(item);

                    var matches = transactionReg.Matches(content).Cast<Match>();
                    if (matches.Count() > 0)
                    {
                        foreach (var match in matches)
                        {
                            var transactionClass = match.Groups[1].ToString();
                            if (File.Exists($@"{solutionPath}\ServiceBus.ApiGateway.Core.Business\TransactionModels\{transactionClass}.cs") && !result.Data.Contains(transactionClass))
                            {
                                result.Data += (string.IsNullOrEmpty(result.Data) ? "" : ",") + transactionClass;
                                result.IsSuccess = true;
                            }
                        }
                    }
                }
            }
            return result;
        }

        private static string GetSettings(string name, Regex settingReg)
        {
            string tmpStr = string.Empty;
            try
            {
                var directoryName = Path.GetDirectoryName(name);
                var files = Directory.GetFiles(directoryName, "*.cs", SearchOption.AllDirectories).Where(x => !x.Contains("\\obj\\"));
                foreach (var file in files)
                {
                    var content = File.ReadAllText(Path.Combine(directoryName, file));
                    var matches = settingReg.Matches(content).Cast<Match>();
                    if (matches.Count() > 0)
                    {
                        foreach (var match in matches)
                        {
                            var setting = match.Groups[1].ToString();
                            tmpStr += (string.IsNullOrEmpty(tmpStr) ? "" : ",") + setting;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + ex.Message;
            }

            return tmpStr.Trim();
        }
        private bool IsLastProjectsEmpty()
        {
            if (SourceLastProjects.Length == 0 || DestLastProjects.Length == 0)
            {
                OutPut += "LastProjects are empty. Get mediators again." + LineFeed;
                return true;
            }
            return false;
        }
        private bool IsSolutionInvalid()
        {
            var solutionName = Path.GetFileNameWithoutExtension(SolutionName);
            var solutionPath = Path.GetDirectoryName(SolutionName);
            if (File.Exists(Path.Combine(solutionPath, solutionName + ".slnx")))
            {
                solutionType = SolutionTypeEnum.Slnx;
                return false;
            }
            else
            if (File.Exists(Path.Combine(solutionPath, solutionName + ".sln")))
            {
                solutionType = SolutionTypeEnum.Sln;
                return false;
            }

            OutPut += $@"Soution {solutionName} does not exist." + LineFeed;
            return true;
        }


        private DeployBoolResult IsDestBranch()
        {
            var currentBranch = GetCurrentBranch();
            if (!currentBranch.IsSuccess || (currentBranch.IsSuccess && currentBranch.Data != DestBranch.Replace("origin/", "")))
            {
                OutPut += "You are not on dest branch." + "Project has error or not build at all.";
                return new DeployBoolResult(false, InPut, OutPut);
            }
            return new DeployBoolResult(true, InPut, OutPut);
        }

        private DeployResultString GetVersionFromBranch(string text)
        {
            var result = new DeployResultString();
            var versionParts = text.Split('.');
            if (versionParts.Count() != 3 || text.LastIndexOf("V") < 0)
                return result;
            result.Data = text.Substring(text.LastIndexOf("V") + 1) + ".0";
            result.IsSuccess = true;
            return result;
        }

        private DeployResultString SetProjectProperty(string name, string version, bool isApplyAll)
        {
            DeployResultString result = new DeployResultString();
            string tmpStr = string.Empty;
            string destVersion = version;
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(name);
                string[] nodes = new string[] { "AssemblyVersion", "FileVersion" };
                foreach (var item in nodes)
                {
                    destVersion = version;
                    XmlNode node = xmlDoc.SelectSingleNode("Project/PropertyGroup/" + item);
                    if (node == null)
                    {
                        XmlNode pathNode = xmlDoc.SelectSingleNode("Project/PropertyGroup");
                        XmlElement elem = xmlDoc.CreateElement(item);
                        elem.InnerText = version;
                        pathNode.AppendChild(elem);
                    }
                    else
                    {
                        if (!isApplyAll)
                        {
                            var prjName = Path.GetFileName(name);
                            string prevVersion = prevDestVersion.ContainsKey(prjName) ? prevDestVersion[prjName] : null;
                            if (!string.IsNullOrEmpty(prevVersion) && ThreeLeftVersion(prevVersion) == ThreeLeftVersion(version))
                            {
                                var tempversion = IncrementVersion(prevVersion);
                                if (string.IsNullOrEmpty(tempversion))
                                {
                                    OutPut += "Error In Version : " + tempversion + LineFeed;
                                    return result;
                                }
                                destVersion = tempversion;
                                node.InnerText = destVersion;
                            }
                            else
                            {
                                node.InnerText = version;
                            }

                        }
                        else
                        {
                            if (ThreeLeftVersion(node.InnerText) != ThreeLeftVersion(version))
                                node.InnerText = version;
                            else
                                destVersion = node.InnerText;

                        }
                    }
                }
                xmlDoc.Save(name);
                result.Data = destVersion;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }
            OutPut += tmpStr;
            return result;
        }

        private DeployResultString SetProjectAssemblyFile(string name, string version, bool isApplyAll)
        {
            DeployResultString result = new DeployResultString();
            string tmpStr = string.Empty;
            try
            {
                StreamReader reader = new StreamReader(name);
                StreamWriter writer = new StreamWriter(name + ".out");
                String line;
                string newVersion = string.Empty;
                string tmpVersion = string.Empty;

                while ((line = reader.ReadLine()) != null)
                {
                    (line, tmpVersion) = ProcessLine(line);
                    writer.WriteLine(line);
                    if (!string.IsNullOrEmpty(tmpVersion))
                        newVersion = tmpVersion;

                    //ToDo This must Check Again
                    //if (!isApplyAll)
                    //{
                    //    version = IncrementVersion(node.InnerText);
                    //    if (string.IsNullOrEmpty(version))
                    //    {
                    //        OutPut += "Error In Version : " + version + LineFeed;
                    //        return result;
                    //    }
                    //}
                    //node.InnerText = version;
                }
                reader.Close();
                writer.Close();

                File.Delete(name);
                File.Move(name + ".out", name);
                //ToDo
                //updateAssemblyResult.IsSuccess = false;
                //tmpStr += "This part must be checked again";
                result.Data = newVersion;
                result.IsSuccess = true;
            }
            catch (Exception ex)
            {
                tmpStr += "Exception : " + LineFeed + ex.Message;
            }
            OutPut += tmpStr;
            return result;
        }

        private string IncrementVersion(string version)
        {
            string result = string.Empty;
            var versionParts = version.Split('.');
            if (int.TryParse(versionParts[versionParts.Length - 1], out int lastPart))
            {
                versionParts[versionParts.Length - 1] = (lastPart + 1).ToString().Trim();
                result = string.Join(".", versionParts);
            }
            return result;
        }
        private string ThreeLeftVersion(string version)
        {
            return string.Join(".", version.Split('.'), 0, 3);

        }

        private bool RemoveProjectsInDifferentPath(string[] selectedProjects)
        {
            var existInDifferentPath = new List<string>();
            var notExistInDifferentPath = new List<string>();
            if (IsLastProjectsEmpty())
                return false;


            foreach (var name in selectedProjects)
            {
                var destProjectPath = GetPrjDirectoryName(DestLastProjects, name);
                if (!string.IsNullOrEmpty(destProjectPath) && GetPrjDirectoryName(SourceLastProjects, name) != destProjectPath)
                    existInDifferentPath.Add(GetPrjFullPath(DestLastProjects, name));
                else
                    notExistInDifferentPath.Add(GetPrjFullPath(SourceLastProjects, name));

            }

            foreach (var item in existInDifferentPath)
            {
                var dataResult = RemoveProject(item);
                OutPut += dataResult.Data + LineFeed;
                if (!dataResult.IsSuccess || HasError(dataResult.Data))
                    return false;
            }

            return true;
        }

        private DeployResultString RemoveProject(string item)
        {
            var result = new DeployResultString();
            var tmpStr = Command(SolutionPath, false, $@"dotnet sln remove {item}", Path.GetFileName(item));
            result.Data += tmpStr + LineFeed;
            if (HasError(tmpStr))
                return result;

            tmpStr = Command(SolutionPath, false, $@"rd /s /q {Path.GetDirectoryName(item)}", null);
            result.Data += tmpStr + LineFeed;
            if (HasError(tmpStr))
                return result;

            result.IsSuccess = true;
            return result;
        }

        #endregion
        private bool IsValidPaths()
        {
            if (UseMsBuild && !File.Exists(Path.Combine(BuildLocation, "MSBuild.exe")))
            {
                OutPut += "MsBuild not found." + LineFeed;
                return false;
            }

            if (!Directory.Exists(PackagePath))
            {
                OutPut += "PackagePath not found." + LineFeed;
                return false;
            }

            return true;
        }

        private void AddLogToConsole(string log)
        {
            realtimeCominucation.DeploymentLog(ReceiverUsernameConsole, log);
        }

        public void MakePublishFiles(PublishModel publishModel)
        {
            ClearInOut();
            if (IsSolutionInvalid())
            {
                //result.OutPut += OutPut;
                //return result;
            }

            try
            {
                string tmpStr = string.Empty;
                var solutionName = GetSolutionName();
                if (Directory.Exists(Path.Combine(SolutionPath, "_PublishZips")))
                    Directory.Delete(Path.Combine(SolutionPath, "_PublishZips"), true);

                if (publishModel.AppBtm ||
                    publishModel.AppBts ||
                    publishModel.AppEsb ||
                    publishModel.AppProxy ||
                    publishModel.AppDahboardapi ||
                    publishModel.AppDashboardui)
                {
                    tmpStr = Command(SolutionPath, false, $@"git checkout {publishModel.BranchName}", null);

                    if (publishModel.AppBtm)
                        DotnetPublish("ApiGateway\\BTM\\ServiceBus.ApiGateway.BTM\\ServiceBus.ApiGateway.BTM.csproj", "Btm", publishModel);

                    if (publishModel.AppBts)
                        DotnetPublish("ApiGateway\\BTS\\ServiceBus.ApiGateway.BTS\\ServiceBus.ApiGateway.BTS.csproj", "Bts", publishModel);

                    if (publishModel.AppEsb)
                        DotnetPublish("ApiGateway\\ServiceBus.ApiGateway.NewWebApi\\ServiceBus.ApiGateway.NewWebApi.csproj", "Esb", publishModel);

                    if (publishModel.AppProxy)
                        DotnetPublish("ApiGateway\\ProxyApi\\ProxyApi.csproj", "Proxy", publishModel);

                    if (publishModel.AppDahboardapi)
                        DotnetPublish("Dashboard\\ServiceBus.Dashboard.Api\\ServiceBus.Dashboard.Api.csproj", "DahboardApi", publishModel);

                    if (publishModel.AppDashboardui)
                        DotnetPublish("Dashboard\\ServiceBus.Dashboard.UI\\ServiceBus.Dashboard.UI.csproj", "DashboardUI", publishModel);
                }


                if (publishModel.SettingBtm)
                    DotnetExportAppsettings("Btm", publishModel);

                if (publishModel.SettingBts)
                    DotnetExportAppsettings("Bts", publishModel);

                if (publishModel.SettingEsb)
                    DotnetExportAppsettings("Esb", publishModel);

                if (publishModel.SettingProxy)
                    DotnetExportAppsettings("Proxy", publishModel);

                if (publishModel.SettingDahboardApi)
                    DotnetExportAppsettings("DahboardApi", publishModel);

                if (publishModel.SettingDashboardUi)
                    DotnetExportAppsettings("DashboardUI", publishModel);

            }
            catch (Exception ex)
            {

                throw;
            }
        }

        private void DotnetPublish(string projectPath, string projectName, PublishModel publishModel)
        {
            string restoreCommand = $"dotnet restore {projectPath}";
            Command(SolutionPath, false, restoreCommand, null);
            string path = $"{projectName}\\#OS#\\#ARC#";

            //ApiGateway\ProxyApi\ProxyApi.csproj
            string publishCommand = $@"dotnet publish {projectPath} --os #OS# -a #ARC# -o _PublishApps\{path} {(publishModel.NoBuild ? "--no-build" : "")} {(publishModel.NoRestore ? "--no-restore" : "")}";
            if (publishModel.ArcWin86)
            {
                string provCommand = publishCommand.Replace("#ARC#", "x86").Replace("#OS#", "win");
                string provPath = path.Replace("#ARC#", "x86").Replace("#OS#", "win");
                Command(SolutionPath, false, provCommand, null);
                MovePublishFile(provPath, publishModel);
            }
            if (publishModel.ArcWin64)
            {
                string provCommand = publishCommand.Replace("#ARC#", "x64").Replace("#OS#", "win");
                string provPath = path.Replace("#ARC#", "x64").Replace("#OS#", "win");
                Command(SolutionPath, false, provCommand, null);
                MovePublishFile(provPath, publishModel);
            }
            //if (publishModel.ArcLin86)
            //{
            //    publishCommand = publishCommand.Replace("#ARC#", "win-x86");
            //}
            if (publishModel.ArcLin64)
            {
                string provCommand = publishCommand.Replace("#ARC#", "x64").Replace("#OS#", "linux");
                string provPath = path.Replace("#ARC#", "x64").Replace("#OS#", "linux");
                Command(SolutionPath, false, provCommand, null);
                MovePublishFile(provPath, publishModel);
            }
        }

        private async void DotnetExportAppsettings(string projectName, PublishModel publishModel)
        {
            var regex = new Regex("\\d{1,3}.\\d{1,3}.\\d{1,3}", RegexOptions.IgnoreCase);
            var matches = regex.Matches(publishModel.BranchName);

            string fixVersion = $"{matches.LastOrDefault()}.0";

            var reqModel = new InfraAppSettingsRequest
            {
                AppNames = new List<string> { projectName },
                Version = fixVersion,
                Environment = publishModel.BankName
            };

            //var result = await infraAppSettingsController.GetAppSettings(reqModel);
            var jsonResult = "{}".ToSafeJson();

            if (!Directory.Exists(Path.Combine(SolutionPath, "_PublishZips")))
                Directory.CreateDirectory(Path.Combine(SolutionPath, "_PublishZips"));

            await File.WriteAllTextAsync(Path.Combine(SolutionPath, "_PublishZips", $"{GetAppsettingFilename(projectName, publishModel)}"), jsonResult, Encoding.UTF8);
        }

        private string FixZipFilename(string input, PublishModel publishModel)
        {
            input += $"-{publishModel.BranchName}";
            input = input
                .Replace("\\", "-")
                .Replace("/", "-")
                .Replace(":", "")
                .Replace("?", "")
                .Replace("\"", "")
                .Replace("*", "")
                .Replace("?", "")
                .Replace("<", "")
                .Replace("?", "")
                .Replace("|", "");
            return input;
        }

        private string GetAppsettingFilename(string projectName, PublishModel publishModel)
        {
            projectName = $"appsettings.{projectName}.{publishModel.BranchName}.json"
                .Replace("\\", "-")
                .Replace("/", "-")
                .Replace(":", "")
                .Replace("?", "")
                .Replace("\"", "")
                .Replace("*", "")
                .Replace("?", "")
                .Replace("<", "")
                .Replace("?", "")
                .Replace("|", "");
            return projectName;
        }

        private void MovePublishFile(string publishPath, PublishModel publishModel)
        {
            //List<string> ignoreFilenames = new List<string>() { "appsettings.json", "appsettings.Development.json", "serilogsettings.json", "appsettingspernode.json", "hostsettings.json" };
            //foreach (var ignoreFilename in ignoreFilenames)
            //{
            //    var localFiles = new DirectoryInfo(Path.Combine(SolutionPath, "_PublishApps", publishPath)).GetFiles(ignoreFilename, SearchOption.TopDirectoryOnly);
            //    foreach (var item in localFiles)
            //        File.Delete(item.FullName);
            //}

            string filename = FixZipFilename(publishPath, publishModel);
            if (!Directory.Exists(Path.Combine(SolutionPath, "_PublishZips")))
                Directory.CreateDirectory(Path.Combine(SolutionPath, "_PublishZips"));
            ZipFile.CreateFromDirectory(Path.Combine(Path.Combine(SolutionPath, "_PublishApps"), publishPath), $"{Path.Combine(SolutionPath, "_PublishZips")}\\{filename}.zip");
        }

        public List<PublishResult> GetPublishFiles()
        {
            //var files = Directory.GetFiles(Path.Combine(SolutionPath, "_PublishZips"), "*", SearchOption.TopDirectoryOnly).ToList();
            if (!Directory.Exists(Path.Combine(SolutionPath, "_PublishZips")))
                return new List<PublishResult>();

            var files = new DirectoryInfo(Path.Combine(SolutionPath, "_PublishZips")).GetFiles("*", SearchOption.TopDirectoryOnly);
            return files.Select(m => new PublishResult { Filename = m.Name, CreateDate = m.CreationTime }).ToList();
        }

        public async void ImportToNexus(List<string> fileNames, string path)
        {
            var files = new DirectoryInfo(Path.Combine(SolutionPath, "_PublishZips")).GetFiles("*", SearchOption.TopDirectoryOnly);
            foreach (var item in files.Where(m => fileNames.Contains(m.Name)))
            {
                var fileData = File.ReadAllBytes(item.FullName);
                await nexusServiceManager.ImportFile(path, fileData, item.Name);
            }
        }

        //public async Task<List<ObjectItem>> GetNexusComponents(string path, string pattern)
        //{
        //    var files = await nexusServiceManager.SearchFiles(path);
        //    return files.Where(m => pattern is null || m.Path.Contains(pattern)).ToList();
        //}

        //public Task InstallApplication()
        //{

        //}

        private void MediatorsNotBuilt(DateTime startDate, string[] selectedPrj)
        {
            //var files = new DirectoryInfo(MediatorsFolderPath).GetFiles("*", SearchOption.TopDirectoryOnly).Where(s => s.CreationTime > startDate).Select(s => s.Name.ToLower());
            //var prjs = selectedPrj.Select(s => !files.Contains((new FileInfo(s)).Name.ToLower());
            //outPut += "\n\r Not Build Mediators : " + (prjs.Any() ? string.Join(Line, prjs) : "0");

            // Create a case-insensitive HashSet for faster lookups
            var mediatorFiles = new HashSet<string>(
                Directory.EnumerateFiles(MediatorsFolderPath, "*.dll")
                    //.Where(filePath => File.GetCreationTime(filePath) > startDate)
                    .Select(filePath => Path.GetFileNameWithoutExtension(filePath)),
                StringComparer.OrdinalIgnoreCase);

            // Filter projects not found in mediators
            var notBuiltProjects = selectedPrj
                .Select(Path.GetFileNameWithoutExtension)
                .Where(projectName => !mediatorFiles.Contains(projectName))
                .ToList();

            // Append results to output
            OutPut += LineFeed + $"{LineFeed}Not Build Mediators: {notBuiltProjects?.Count}/{selectedPrj?.Count()} {LineFeed}" +
                      (notBuiltProjects.Count > 0 ? string.Join(LineFeed, notBuiltProjects) : "");

        }

        public  List<string> GetProjectPathsFromXml(string xmlContent)
        {
            List<string> projectPaths = new List<string>();

            try
            {
                XDocument doc = XDocument.Parse(xmlContent);

                // Find all Project elements and get their Path attributes
                var projects = doc.Descendants("Project");

                foreach (var project in projects)
                {
                    var pathAttribute = project.Attribute("Path");
                    if (pathAttribute != null && !string.IsNullOrWhiteSpace(pathAttribute.Value))
                    {
                        projectPaths.Add(pathAttribute.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                OutPut += "Error in slx : " +ex.Message + LineFeed;
            }

            return projectPaths;
        }
    }
}
