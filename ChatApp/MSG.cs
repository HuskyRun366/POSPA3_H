public enum MSGTypes
{
    msg,
    createRoom,
    joinRoom
}
public class MSG
{
    public string sender { get; set; }
    public string nachricht { get; set; }
    public MSGTypes type { get; set; }
    public string roomName { get; set; }
}