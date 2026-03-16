using Network;

namespace ChatServer;

public class Receiver
{
    public Transfer<MSG> Transfer { get; set; }
    public string? Username { get; set; }
    public int UserId { get; set; }
    public string Color { get; set; } = "#FFFFFF";
    public string ImageBase64 { get; set; } = "";
    public HashSet<string> JoinedRooms { get; set; } = new();

    public Receiver(Transfer<MSG> transfer)
    {
        Transfer = transfer;
    }
}
