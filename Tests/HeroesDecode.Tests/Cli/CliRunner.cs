using System.Diagnostics;

namespace HeroesDecode.Tests.Cli;

/// <summary>
/// Runs the cli in its own process, since it writes to the console and keeps static state for the lifetime of the process.
/// </summary>
internal static class CliRunner
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(60);

    public static async Task<CliResult> RunAsync(params string[] args)
    {
        ProcessStartInfo startInfo = new("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        startInfo.ArgumentList.Add(Path.Combine(AppContext.BaseDirectory, "HeroesDecode.dll"));

        foreach (string arg in args)
            startInfo.ArgumentList.Add(arg);

        using Process process = Process.Start(startInfo) ?? throw new InvalidOperationException("The cli process could not be started.");
        using CancellationTokenSource cancellation = new(_timeout);

        try
        {
            Task<string> output = process.StandardOutput.ReadToEndAsync(cancellation.Token);
            Task<string> error = process.StandardError.ReadToEndAsync(cancellation.Token);

            await process.WaitForExitAsync(cancellation.Token);

            return new CliResult(process.ExitCode, await output, await error);
        }
        catch (OperationCanceledException)
        {
            process.Kill(true);
            throw new TimeoutException($"The cli did not exit within {_timeout}.");
        }
    }
}