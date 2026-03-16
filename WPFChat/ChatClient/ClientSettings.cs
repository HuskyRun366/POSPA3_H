using System.IO;
using System.Xml.Serialization;

namespace ChatClient;

public class ClientSettings
{
    public string ServerIp { get; set; } = "127.0.0.1";
    public string ServerPort { get; set; } = "12345";
    public string LastUsername { get; set; } = "";

    private static readonly string FilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "WPFChat", "settings.xml");

    public static ClientSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var serializer = new XmlSerializer(typeof(ClientSettings));
                using var stream = File.OpenRead(FilePath);
                return (ClientSettings)serializer.Deserialize(stream)!;
            }
        }
        catch { }
        return new ClientSettings();
    }

    public void Save()
    {
        try
        {
            var dir = Path.GetDirectoryName(FilePath)!;
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var serializer = new XmlSerializer(typeof(ClientSettings));
            using var stream = File.Create(FilePath);
            serializer.Serialize(stream, this);
        }
        catch { }
    }
}
