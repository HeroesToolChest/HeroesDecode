namespace HeroesDecode.Tests.Cli;

internal sealed record CliResult(int ExitCode, string Output, string Error)
{
    public string[] Lines => Output.ReplaceLineEndings("\n").Split('\n');

    public JsonElement Json => JsonSerializer.Deserialize<JsonElement>(Output);
}