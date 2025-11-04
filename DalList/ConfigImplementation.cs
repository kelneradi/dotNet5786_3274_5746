// DalList/ConfigImplementation.cs
namespace Dal;
using DalApi;

public class ConfigImplementation : IConfig
{
    public System.DateTime Clock
    {
        get => Config.Clock;
        set => Config.Clock = value;
    }

    public void Reset() => Config.Reset();
}
