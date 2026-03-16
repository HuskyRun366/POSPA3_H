using System.Xml.Serialization;

namespace Network;

public class MSG
{
    // message types:
    // client -> server: REGISTER, LOGIN, CREATE_ROOM, JOIN_ROOM, LEAVE_ROOM, MESSAGE, PRIVATE_MESSAGE, SET_IMAGE, SET_COLOR
    // server -> client: REGISTER_RESULT, LOGIN_RESULT, ROOM_LIST, ROOM_JOINED, ROOM_LEFT,
    //                   MESSAGE, PRIVATE_MESSAGE, USER_JOINED, USER_LEFT, PROFILE_IMAGE, ONLINE_USERS, ERROR

    public string Type { get; set; } = "";
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
    public string Room { get; set; } = "";
    public string Content { get; set; } = "";
    public string Color { get; set; } = "#FFFFFF";
    public string ImageBase64 { get; set; } = "";
    public string Recipient { get; set; } = "";
    public bool Success { get; set; }
    public string Error { get; set; } = "";
    public string Timestamp { get; set; } = "";

    [XmlArray("Items")]
    [XmlArrayItem("Item")]
    public List<string> Items { get; set; } = new();
}
