using QSD_Client_plugin.Models.Interfaces;

/// <summary>
/// Factory to create body parts using supported libraries, if the library is not supported u have to manually create the joint structure
/// </summary>
public interface IBodyPartFactory
{
    BaseBodyAdapter CreateAdapter();
}