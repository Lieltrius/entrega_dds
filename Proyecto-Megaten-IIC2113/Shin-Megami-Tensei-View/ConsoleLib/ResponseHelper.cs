namespace Shin_Megami_Tensei_View.ConsoleLib;


public class ResponseHelper
{
    private readonly View _view;

    public ResponseHelper(View view)
    { _view = view; }
    
    public void PrintTeamFileOptions(List<string> teamFiles)
    {
        _view.WriteLine("Elige un archivo para cargar los equipos");

        for (int i = 0; i < teamFiles.Count; i++)
        {
            var name = Path.GetFileName(teamFiles[i]);
            _view.WriteLine($"{i}: {name}");
        }
    }

    public void PrintInvalidTeamFile()
    {
        _view.WriteLine("Archivo de equipos inválido");
    }
    
    public Response ReadTeamFileSelection(List<string> teamFiles)
    {
        var input = _view.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(input)) { return Response.BuildInvalidOptionResponse(); }
        if (!int.TryParse(input, out var index)) { return Response.BuildInvalidOptionResponse(); }
        if (index < 0 || index >= teamFiles.Count) { return Response.BuildInvalidOptionResponse(); }
        return Response.BuildSelectTeamFileResponse(index);
    }

    public void PrintWinnerTeam()
    {
        
    }
}