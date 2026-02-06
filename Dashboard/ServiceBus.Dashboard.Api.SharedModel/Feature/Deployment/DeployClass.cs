using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Dashboard.Feature.Deployment
{
    public class DeploymentOption
    {
        public bool UseDeployment { get; set; }
        public List<string> DeploymentAccessUsers { get; set; } = new List<string>();
        public bool IsAccessContradiction { get; set; }
        public List<string> ContradictionAccessUsers { get; set; } = new List<string>();
        public string BuildLocation { get; set; }
        public string SolutionName { get; set; }
        public string MediatorsFolderPath { get; set; }
        public string TempFolderPath { get; set; }
        public string GitUrl { get; set; }
        public int CacheTimeOut { get; set; } = 5 * 60;
        public List<string> IgnorePathMediator { get; set; } = new List<string>();
        public string PackagePath { get; set; }
        public bool UseMsBuild { get; set; }
        public List<string> OldDashboardAccessUsers { get; set; } = new List<string>();

        public void Set(DeploymentOption deploymentOption)
        {
            UseDeployment = deploymentOption.UseDeployment;
            DeploymentAccessUsers = deploymentOption.DeploymentAccessUsers;
            IsAccessContradiction = deploymentOption.IsAccessContradiction;
            ContradictionAccessUsers = deploymentOption.ContradictionAccessUsers;
            BuildLocation = deploymentOption.BuildLocation;
            SolutionName = deploymentOption.SolutionName;
            MediatorsFolderPath = deploymentOption.MediatorsFolderPath;
            TempFolderPath = deploymentOption.TempFolderPath;
            GitUrl = deploymentOption.GitUrl;
            CacheTimeOut = deploymentOption.CacheTimeOut;
            IgnorePathMediator = deploymentOption.IgnorePathMediator;
            PackagePath = deploymentOption.PackagePath;
            UseMsBuild = deploymentOption.UseMsBuild;
            OldDashboardAccessUsers = deploymentOption.OldDashboardAccessUsers;
        }
    }

    public class DeployResultString
    {
        public bool IsSuccess { get; set; }
        public string Data { get; set; } = string.Empty;
        public string InPut { get; set; }
        public string OutPut { get; set; }
        public DeployResultString()
        {
        }

        public DeployResultString(string data, string inPut, string outPut)
        {
            Data = data;
            InPut = inPut;
            OutPut = outPut;
        }
    }

    public class DeployArrayResult
    {
        public bool IsSuccess { get; set; }
        public string[] Data { get; set; } = { };
        public string InPut { get; set; }
        public string OutPut { get; set; }
    }


    public class DeployBoolResult
    {
        public bool Data { get; set; }
        public string InPut { get; set; }
        public string OutPut { get; set; }

        public DeployBoolResult()
        {
        }

        public DeployBoolResult(bool data, string inPut, string outPut)
        {
            Data = data;
            InPut = inPut;
            OutPut = outPut;
        }
    }

    public class Branches
    {
        public string Source { get; set; }
        public string Dest { get; set; }

        public Branches(string source, string dest)
        {
            Source = source;
            Dest = dest;
        }
    }

    public class Password
    {
        public string Text { get; set; }

        public Password(string text)
        {
            Text = text;
        }
    }


    public class SelectedProjects
    {
        public string Source { get; set; }
        public string Dest { get; set; }
        public string[] Projects { get; set; }
        public int CpuCount { get; set; } = 2;
        public bool WithRestore { get; set; } = false;
        public SelectedProjects(string source, string dest, string[] projects, int cpuCount = 0, bool withRestore = false)
        {
            Source = source;
            Dest = dest;
            Projects = projects;
            WithRestore = withRestore;
            CpuCount = cpuCount;

        }
    }


    public class ApplyAllModel
    {
        public int Action { get; set; }
        public string Dest { get; set; }
        public int CpuCount { get; set; } = 0;
        public bool WithRestore { get; set; } = false;


        public ApplyAllModel(string dest, int action, int cpuCount, bool withRestore)
        {
            Dest = dest;
            Action = action;
            CpuCount = cpuCount;
            WithRestore = withRestore;
        }
    }

    public class DeployListResult
    {
        public bool IsSuccess { get; set; }
        public string[] Data { get; set; }
    }

    public enum ApplyAction
    {
        Settings = 1,
        Version = 2,
        Build = 4
    }

    public class PublishModel
    {
        public string BranchName { get; set; }
        public string BankName { get; set; }
        public bool AppEsb { get; set; }
        public bool AppProxy { get; set; }
        public bool AppBtm { get; set; }
        public bool AppBts { get; set; }
        public bool AppDashboardui { get; set; }
        public bool AppDahboardapi { get; set; }
        public bool SettingEsb { get; set; }
        public bool SettingProxy { get; set; }
        public bool SettingBtm { get; set; }
        public bool SettingBts { get; set; }
        public bool SettingDashboardUi { get; set; }
        public bool SettingDahboardApi { get; set; }
        public bool NoBuild { get; set; }
        public bool NoRestore { get; set; }
        public bool ArcWin86 { get; set; }
        public bool ArcWin64 { get; set; }
        public bool ArcLin86 { get; set; }
        public bool ArcLin64 { get; set; }
    }

    public class PublishResult
    {
        public string Filename { get; set; }
        public DateTime CreateDate { get; set; }
    }

    public enum SolutionTypeEnum
    {
        UnKnown,
        Sln,
        Slnx
    }

}
