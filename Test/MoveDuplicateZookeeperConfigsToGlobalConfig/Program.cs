using ServiceBus.ApiGateway.Infra.Zookeeper;
using System.Text.Json;

namespace MoveDuplicateZookeeperConfigsToGlobalConfig;

internal class Program
{
	static ZooKeeperClient _zookeeper = null;
	static string[] _apps = new[] { "Esb", "Proxy", "Btm", "Bts", "DashboardApi", "DashboardUi" };
	static Dictionary<string, ZookeeperDuplicateNodeModel> _duplicateNodes = new();
	const string _zookeeperRootPathToRead = "/"; // other examples: "/temp", "/temp1/temp2"
	const string _zookeeperRootPathToSaveDefault = "/GlobalConfig";
	static string _zookeeperRootPathToSave = _zookeeperRootPathToSaveDefault;
	const string _filePathDefault = "D:\\GlobalConfig.json";
	static string _filePath = _filePathDefault;
	static bool _command_1_Executed = false;
	static bool _deleteDuplicateExistingZookeeperConfigs = false;
	static JsonSerializerOptions _jsonSerializerOptions = new JsonSerializerOptions { WriteIndented = true };
	const bool _universalDeleteControlFlag = true;

	static async Task Main(string[] args)
	{
		await Prompt();
	}

	static async Task Prompt()
	{
		PromptZookeeperAddress();

		int command = 0;

		while (command != 4)
		{
			Console.WriteLine("1. Find duplicates and save in file...");
			Console.WriteLine("2. Save in Zookeeper from the file...");
			Console.WriteLine("3. Delete existing duplicate configs and nodes from zookeeper...");
			Console.WriteLine("4. Exit");
			string commandStr = Console.ReadLine();
			bool parseResult = int.TryParse(commandStr, out command);

			if (!parseResult)
			{
				Console.WriteLine("Please enter only numbers between 1-3");
				Console.WriteLine();
				continue;
			}

			try
			{
				if (command == 1)
				{
					Console.WriteLine($"Enter file path. Or press enter for default ({_filePathDefault})");
					bool filePathIsValid = GetFilePath();

					if (!filePathIsValid)
						continue;

					PromptDeletingExistingConfgis();

					await HandleAllAppsAsync();

					SaveDuplicatesInFile();

					if (_deleteDuplicateExistingZookeeperConfigs)
					{
						await DeleteZookeeperDuplicateConfigsAsync();
					}

					Console.WriteLine();
					WriteSuccessMessage("done.");
					Console.WriteLine();
					_command_1_Executed = true;
				}
				else if (command == 2)
				{
					bool filePathIsValid = PromptGlobalConfigFileToRead();

					if (!filePathIsValid)
						continue;

					Console.WriteLine($"Root path to save on Zookeeper? (default: {_zookeeperRootPathToSaveDefault})");
					string enteredZookeeperRootPathToSave = Console.ReadLine();
					_zookeeperRootPathToSave = string.IsNullOrEmpty(enteredZookeeperRootPathToSave) ? _zookeeperRootPathToSaveDefault : enteredZookeeperRootPathToSave;

					bool success = await SaveOnZookeeperAsync();

					if (success)
					{
						WriteSuccessMessage("done.");
					}

					Console.WriteLine();
				}
				else if (command == 3)
				{
					bool filePathIsValid = PromptGlobalConfigFileToRead();

					if (!filePathIsValid)
						continue;

					await DeleteZookeeperDuplicateConfigsAsync();

					Console.WriteLine();
					WriteSuccessMessage("done.");
				}
				else if (command == 4)
				{
					continue;
				}
				else
				{
					Console.WriteLine("Please enter only numbers between 1-4");
				}
			}
			catch (Exception ex)
			{
				WriteErrorMessage(ex.Message);
				Console.WriteLine();
				Console.WriteLine();
			}
		}
	}

	static void PromptZookeeperAddress()
	{
		Console.WriteLine("Enter Zookeeper address: (like: 10.100.7.23:2181)");
		string zookeeperAddress = Console.ReadLine();

		_zookeeper = new(zookeeperAddress, 9999999);
	}

	private static bool PromptGlobalConfigFileToRead()
	{
		if (_command_1_Executed)
		{
			Console.WriteLine($"Enter file path to read global configs. Or press enter to select previously specified file ({_filePath})");
		}
		else
		{
			Console.WriteLine($"Enter file path to read global configs. Or press enter for default ({_filePathDefault})");
		}

		bool filePathIsValid = GetFilePath(checkExistance: true);
		return filePathIsValid;
	}

	static void PromptDeletingExistingConfgis()
	{
		Console.WriteLine();
		Console.WriteLine("Delete existing duplicate configs and nodes from apps? yes: press d. no: press enter or other keys");

		string shouldDeleteExistingDuplicateNodes = Console.ReadLine();
		if (!string.IsNullOrEmpty(shouldDeleteExistingDuplicateNodes) && shouldDeleteExistingDuplicateNodes.ToUpper() == "D")
			_deleteDuplicateExistingZookeeperConfigs = true;
		else
			_deleteDuplicateExistingZookeeperConfigs = false;
	}

	static bool GetFilePath(bool checkExistance = false)
	{
		string enteredFilePath = Console.ReadLine();
		if (!string.IsNullOrEmpty(enteredFilePath))
		{
			if (!ValidateFilePath(enteredFilePath))
			{
				return false;
			}

			_filePath = enteredFilePath;
		}
		else
		{
			_filePath = string.IsNullOrEmpty(_filePath) ? _filePathDefault : _filePath;
		}

		if (checkExistance && !File.Exists(_filePath))
		{
			Console.WriteLine();
			WriteErrorMessage("File not exists.");
			Console.WriteLine();

			return false;
		}

		return true;
	}

	static async Task HandleAllAppsAsync()
	{
		//List<Task> tasks = new();
		foreach (var app in _apps)
		{
			await HandleAppAsync(app, $"{GetZookeeperRootPathToRead()}/{app}");
			//tasks.Add(HandleApp(app, $"/temp/{app}"));
		}

		//await Task.WhenAll(tasks);
	}

	static async Task HandleAppAsync(string originatorApp, string configName)
	{
		var currentChildren = await _zookeeper.GetConfigChilds(configName);

		string originatorFullConfigName = null;
		foreach (var node in currentChildren)
		{
			//exclude IP nodes
			if (char.IsNumber(node[0]))
				continue;

			originatorFullConfigName = $"{configName}/{node}";

			bool hasChildren = (await _zookeeper.GetConfigChilds(originatorFullConfigName)).Any();
			if (hasChildren)
			{
				await HandleAppAsync(originatorApp, $"{configName}/{node}");
			}

			else
			{
				bool shouldLinePut = false;
				foreach (var currentApp in _apps.Where(x => x != originatorApp))
				{
					string currentAppConfigName = $"{GetZookeeperRootPathToRead()}/{currentApp}{configName[configName.IndexOf("/default")..]}/{node}"; // example: /temp/Proxy/default/NodeControlUnit/ServerUsername

					bool exists = await _zookeeper.IsExists(currentAppConfigName);

					if (!exists)
						continue;

					string originatorAppConfigValue = await _zookeeper.GetConfigValue(originatorFullConfigName);
					string currentAppConfigValue = await _zookeeper.GetConfigValue(currentAppConfigName);
					bool valuesAreSame = originatorAppConfigValue.Equals(currentAppConfigValue);

					if (!valuesAreSame)
						continue;

					int appConfigRawFirstIndex = GetZookeeperRootPathToReadLength() + originatorApp.Length + "default/".Length;
					string configNameRaw = $"{configName[appConfigRawFirstIndex..]}/{node}"; //example: /NodeControlUnit/ServerUsername

					bool configNameKeyExists = _duplicateNodes.TryGetValue(configNameRaw, out var model);

					if (!configNameKeyExists)
						model = new();

					model.ConfigValue = originatorAppConfigValue;
					model.Apps.Add(originatorApp);
					model.Apps.Add(currentApp);

					if (!configNameKeyExists)
						_duplicateNodes.Add(configNameRaw, model);

					shouldLinePut = true;
					Console.WriteLine($"{originatorFullConfigName} ---> {currentApp.Replace("/default", "")}");
				}
				if (shouldLinePut)
				{
					Console.WriteLine($"----------------------------------");
				}
			}
		}
	}

	static bool SaveDuplicatesInFile()
	{
		if (File.Exists(_filePath))
		{
			File.Delete(_filePath);
		}

		try
		{
			var json = JsonSerializer.Serialize(_duplicateNodes, _jsonSerializerOptions);

			File.WriteAllText(_filePath, json);
		}
		catch (Exception ex)
		{
			WriteErrorMessage(ex.Message);

			return false;
		}

		return true;
	}

	static async Task<bool> SaveOnZookeeperAsync()
	{
		try
		{
			if (!File.Exists(_filePath))
			{
				Console.WriteLine($"The file doesn't exist.");
				return false;
			}

			var globalConfigs = JsonSerializer.Deserialize<Dictionary<string, ZookeeperDuplicateNodeModel>>(File.ReadAllText(_filePath), _jsonSerializerOptions);

			Console.WriteLine("Saving configs on Zookeeper started...");
			Console.WriteLine();

			foreach (var node in globalConfigs)
			{
				await _zookeeper.SaveAbsolutePathValue($"{_zookeeperRootPathToSave}{node.Key}", node.Value.ConfigValue);
			}

			return true;
		}
		catch (Exception ex)
		{
			WriteErrorMessage(ex.Message);
			return false;
		}
	}

	static bool ValidateFilePath(string filePath)
	{
		try
		{
			if (File.Exists(filePath))
				return true;

			using var file = File.Create(filePath, 512, FileOptions.Asynchronous);
			file.Close();
			File.Delete(filePath);
			return true;
		}
		catch (Exception ex)
		{
			WriteErrorMessage(ex.Message);
			Console.WriteLine();

			return false;
		}
	}

	static string GetZookeeperRootPathToRead()
	{
		return (_zookeeperRootPathToRead == "/" || string.IsNullOrEmpty(_zookeeperRootPathToRead)) ? "" : _zookeeperRootPathToRead;
	}

	static int GetZookeeperRootPathToReadLength()
	{
		return (_zookeeperRootPathToRead == "/" || string.IsNullOrEmpty(_zookeeperRootPathToRead)) ? 1 : _zookeeperRootPathToRead.Length + 1;
	}

	static void WriteErrorMessage(string message)
	{
		Console.ForegroundColor = ConsoleColor.Red;
		Console.WriteLine(message);
		Console.ResetColor();
	}

	static void WriteSuccessMessage(string message)
	{
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine(message);
		Console.ResetColor();
	}

	static async Task DeleteZookeeperDuplicateConfigsAsync()
	{
		var globalConfigs = JsonSerializer.Deserialize<Dictionary<string, ZookeeperDuplicateNodeModel>>(File.ReadAllText(_filePath), _jsonSerializerOptions);

		try
		{
			foreach (var node in globalConfigs.Keys)
			{
				foreach (var app in globalConfigs[node].Apps)
				{
					string configToDelete = $"{GetZookeeperRootPathToRead()}/{app}/default{node}";

					if (_universalDeleteControlFlag)
					{
						await _zookeeper.DeleteAbsolutePathValue(configToDelete);
						Console.WriteLine($"{configToDelete} ----> deleted");
					}
				}
			}
		}
		catch (Exception ex)
		{
			WriteErrorMessage("Error while deleting zookeeper duplicate confgis");
			Console.WriteLine();
			WriteErrorMessage(ex.Message);
		}

		try
		{
			await DeleteLeftoverZookeeperEmptyNodesAsync(globalConfigs);
		}
		catch (Exception ex)
		{
			WriteErrorMessage("Error while deleting zookeeper leftover empty nodes");
			Console.WriteLine();
			WriteErrorMessage(ex.Message);
		}
	}

	static async Task DeleteLeftoverZookeeperEmptyNodesAsync(Dictionary<string, ZookeeperDuplicateNodeModel> globalConfigs = null)
	{
		globalConfigs ??= JsonSerializer.Deserialize<Dictionary<string, ZookeeperDuplicateNodeModel>>(File.ReadAllText(_filePath), _jsonSerializerOptions);

		// todo: for better performance we better hold empty nodes in a collection like hashset and delete all of 'em after the loops
		//HashSet<string> nodes = new();
		foreach (var node in globalConfigs.Keys)
		{
			foreach (var app in globalConfigs[node].Apps)
			{
				string fullNode = $"{GetZookeeperRootPathToRead()}/{app}/default{node}";

				int index = fullNode.LastIndexOf('/');
				while (index > 0)
				{
					string currentNode = fullNode.Substring(0, index);
					//nodes.Add(currentNode);
					fullNode = currentNode;
					index = fullNode.LastIndexOf('/');

					bool exists = await _zookeeper.IsExists(currentNode);
					bool hasChildren = true;

					if (exists)
					{
						hasChildren = (await _zookeeper.GetConfigChilds(currentNode))?.Any() ?? false;
					}

					bool hasValue = !string.IsNullOrEmpty((await _zookeeper.GetConfigValue(currentNode)));

					if (!hasChildren && !hasValue && _universalDeleteControlFlag)
					{
						await _zookeeper.DeleteAbsolutePathValue(currentNode);

						Console.WriteLine($"empty node: {fullNode} ----> deleted");
					}
				}
			}
		}
	}

	class ZookeeperDuplicateNodeModel
	{
		public string ConfigValue { get; set; }
		public HashSet<string> Apps { get; set; } = new();
	}
}