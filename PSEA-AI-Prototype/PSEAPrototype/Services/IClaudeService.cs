namespace PSEAPrototype.Services;

public interface IClaudeService
{
    Task<string> GenerateAsync(string prompt);
}
