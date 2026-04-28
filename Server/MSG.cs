public enum MSGType
{
    Clicked,
    Start,
    End,
    Switch
}    
public class MSG
{
    public MSGType type { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public bool starter { get; set; }
    
}