using QSD_Client_plugin.Enums;
using QSD_Client_plugin.Models.Interfaces;

namespace QSD_Client_plugin.Models.Adapters;

public abstract class AbstractHandAdapter : BaseBodyAdapter
{
    // Get the root joint (wrist)
    public Joint GetRoot(HandTypes handType)
    {
        if (Root == null) Root = CreateRoot(handType); // Defer to the implementation in derived classes

        return Root;
    }

    /// <summary>
    ///     Create the root wrist joint and all its child joints (fingers)
    /// </summary>
    /// <param name="handType"></param>
    /// <returns></returns>
    protected abstract Joint CreateRoot(HandTypes handType);
}