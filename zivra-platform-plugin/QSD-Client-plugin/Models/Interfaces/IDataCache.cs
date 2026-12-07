namespace QSD_Client_plugin.interfaces;

public interface IDataCache<T>
{
    void SaveData(string key, T value);
    void DeleteData(string key);
    void DeleteOldestData();
}