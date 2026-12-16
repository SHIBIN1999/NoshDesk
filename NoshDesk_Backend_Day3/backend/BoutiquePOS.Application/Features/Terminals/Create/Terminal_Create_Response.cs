namespace BoutiquePOS.Application.Features.Terminals.Create;

public class Terminal_Create_Response
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
