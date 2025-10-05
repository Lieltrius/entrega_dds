namespace Shin_Megami_Tensei_View.ConsoleLib;

public class Response
{
    public readonly ResponseType Type;
    public readonly int Index;
    
    private Response(ResponseType type, int index)
    {
        Type = type;
        Index = index;
    }
    
    public static Response BuildSelectTeamFileResponse(int index) 
    { return new(ResponseType.SelectTeamFile, index); }

    public static Response BuildInvalidOptionResponse()
    { return new(ResponseType.InvalidOption, -1); }
}