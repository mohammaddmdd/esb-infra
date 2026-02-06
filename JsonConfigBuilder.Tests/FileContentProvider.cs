using System.IO;
using System.Text.RegularExpressions;

namespace JsonConfigBuilder.Tests
{
    internal class FileContentProvider
    {
        public static string ProvideNewContent()
        {
           return @"{
                      ""RequestManagerOptions"": {
                        ""TestModeEnableq"": ""false"",
                        ""AllApisCharacter"": ""x"",
                        ""RequestQueueName"": ""test"",
                        ""ResponseSignPrivateKeyPath"": """",
                        ""MediatorOptions"": {
                          ""#CoreHttpUsecaseRunnerUsername"": ""admin"",
                          ""#CoreHttpUsecaseRunnerPassword"": ""abcd1234"",
                          ""CoreHttpUsecaseRunnerIP"": ""127.0.0.1"",
                          ""CoreHttpUsecaseRunnerCurrentBranch"": ""100"",
                          ""CMSHttpUsername"": ""99990207"",
                          ""CMSHttpPassword"": ""salam1234"",
                          ""FacilityDepositAccount"": ""1.10.1.44"",
                          ""FacilityWithdrawalAccount"": ""1.10.1.44"",
                        }
                      },
                      ""CloudOptions"": {
                        ""Networks"": [
                          {
                            ""Address"": ""192.168.2.0"",
                            ""Netmask"": 24
                          },
                          {
                            ""Address"": ""10.20.10.0"",
                            ""Netmask"": 24
                          }
                        ]
                      },

                      ""UseCache1"": true,
                      ""RedisConfigurations"": {
                        ""UseCache"": true,
	                    ""JustTest"" :[
	                     {
                            ""Address"": ""192.168.2.0"",
                            ""Netmask"": 24
                          },
                          {
                            ""Address"": ""10.20.10.0"",
                            ""Netmask"": 24
                          }
	                    ],
	                    
	                    
                        ""FillRedisOnInit"": true,
                        ""RefreshConnectionRetryCount"": 20,
                      }
                   
                    }";
        }

        public static string ProvideLiveContent()
        {
            return @"{
                  ""RequestManagerOptions"": {
                    ""TestModeEnable"": ""false"",
                    ""AllApisCharacter"": ""x"",
                    ""NoApiCharacter"": ""-"",
                    
                    ""MediatorOptions"": {
                      ""CoreHttpUsecaseRunnerUsername"": ""999"",
                      ""#CoreHttpUsecaseRunnerPassword"": ""sf56dpa"",
                      ""#CoreHttpUsecaseRunnerIP"": ""127.0.0.1"",
                      ""CoreHttpUsecaseRunnerCurrentBranch"": ""995"",
                      ""FacilityDepositAccount"": ""1.10.100.1"",      
                      ""SabteAsnadHttpUsername"": ""vice"",
                      
                    }
                  },

                  ""CloudOptions"": {
                    ""Networks"": [
                     
                      {
                        ""Address"": ""138.201.6.88"",
                        ""Netmask"": 29
                      },
                      {
                        ""Address"": ""148.251.97.240"",
                        ""Netmask"": 28
                      },
                      {
                        ""Address"": ""185.121.243.192"",
                        ""Netmask"": 29
                      },
                      {
                        ""Address"": ""185.133.152.192"",
                        ""Netmask"": 29
                      },
                    ]
                  },
                  ""QueueConfiguration"": {
                    ""QueueUserName"": ""n"",
                    ""QueuePassWord"": ""a"",
                  }
                }";
        }

        public static string ProvideExpectedContent()
        {
            return @"{
              ""RequestManagerOptions"": {
                ""TestModeEnableq"": ""false- Added"",
                ""AllApisCharacter"": ""x"",
                ""RequestQueueName"": ""test- Added"",
                ""ResponseSignPrivateKeyPath"": ""- Added"",
                ""MediatorOptions"": {
                  ""#CoreHttpUsecaseRunnerUsername"": ""999"",
                  ""#CoreHttpUsecaseRunnerPassword"": ""sf56dpa"",
                  ""CoreHttpUsecaseRunnerIP"": ""127.0.0.1"",
                  ""CoreHttpUsecaseRunnerCurrentBranch"": ""995"",
                  ""CMSHttpUsername"": ""Added"",
                  ""CMSHttpPassword"": ""Added"",
                  ""FacilityDepositAccount"": ""1.10.100.1"",
                  ""FacilityWithdrawalAccount"": ""Added""
                }
              },
              ""CloudOptions"": {
                ""Networks"": [
                  {
                    ""Address"": ""138.201.6.88"",
                    ""Netmask"": 29
                  },
                  {
                    ""Address"": ""148.251.97.240"",
                    ""Netmask"": 28
                  },
                  {
                    ""Address"": ""185.121.243.192"",
                    ""Netmask"": 29
                  },
                  {
                    ""Address"": ""185.133.152.192"",
                    ""Netmask"": 29
                  }
                ]
              },
              ""UseCache1"": ""True- Added"",
              ""RedisConfigurations"": {
                ""UseCache"": ""True- Added"",
                ""JustTest"": ""[{Address:192.168.2.0,Netmask:24},{Address:10.20.10.0,Netmask:24}]- Added"",
                ""FillRedisOnInit"": ""True- Added"",
                ""RefreshConnectionRetryCount"": ""20- Added""
              }
            }";
        }
    }
}