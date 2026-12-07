using QSD_Client_plugin.interfaces;
using QSD_Client_plugin.models;

namespace QSD_Client_plugin.Models;

internal class LocalStorageBvhDataCache 
{
    private readonly string _persistentDataPath;
    const string FileExtension = ".bvh";

    public LocalStorageBvhDataCache(string persistentDataPath)
    {
        _persistentDataPath = persistentDataPath;
    }

/*    public void SaveData(string key, BvhTransformer transformer)
    {
        var fileName = Path.Combine(_persistentDataPath, $"{key}{FileExtension}");

        if (File.Exists(fileName)) throw new InvalidOperationException($"File {fileName} already exists.");

        var value = transformer.Transform();
        File.WriteAllText(fileName, value);
    }*/

    public void DeleteData(string key)
    {
        var fileName = Path.Combine(_persistentDataPath, $"{key}");

        if (File.Exists(fileName)) throw new InvalidOperationException($"File {fileName} already exists.");

        File.Delete(fileName);
    }


    public void DeleteOldestData()
    {
        var files = Directory.GetFiles(_persistentDataPath);
        var oldestFile = files.OrderBy(f => new FileInfo(f).CreationTime).First();

        File.Delete(oldestFile);
    }
}