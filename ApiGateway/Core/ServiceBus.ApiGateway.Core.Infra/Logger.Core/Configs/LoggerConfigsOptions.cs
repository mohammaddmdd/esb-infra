using System;

namespace ServiceBus.ApiGateway.Core.Infra.Logger.Core.Configs
{
    public class LoggerConfigsOptions
    {
        private string _internalLoggerFileDir;
        private string _dataBaseTargetConnectionStringName;
        public string LogFileDir { get; set; }
        public string InternalLoggerFileDir
        {
            get
            {
                return _internalLoggerFileDir;
            }
            set
            {
                _internalLoggerFileDir = string.IsNullOrWhiteSpace(value) ? AppDomain.CurrentDomain.BaseDirectory : (value.EndsWith("\\") ? value : value + "\\");
                _internalLoggerFileDir += "InternalLoggerFile.txt";
            }
        }

        public string DataBaseTargetConnectionStringName
        {
            get => _dataBaseTargetConnectionStringName;
            set
            {
                _internalLoggerFileDir = value;
                _dataBaseTargetConnectionStringName = "LoggerContext";
            }
        }
    }
}
