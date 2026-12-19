using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ConfigLoader;

public static class SettingsReader
{
    public static Dictionary<string, string> Read(string yaml)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(new CamelCaseNamingConvention())
            .Build();
        return deserializer.Deserialize<Dictionary<string, string>>(new StringReader(yaml));
    }
}
