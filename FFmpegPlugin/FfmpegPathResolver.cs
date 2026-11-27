namespace FFmpegPlugin;

internal static class FfmpegPathResolver
{
    internal static string Resolve(string pluginDirectory)
        => Resolve(pluginDirectory, OperatingSystem.IsWindows() ? "ffmpeg.exe" : "ffmpeg");

    internal static string ResolveFfprobe(string pluginDirectory)
        => Resolve(pluginDirectory, OperatingSystem.IsWindows() ? "ffprobe.exe" : "ffprobe");

    private static string Resolve(string pluginDirectory, string executableName)
    {
        string pluginPath = Path.Combine(pluginDirectory, executableName);
        if (File.Exists(pluginPath))
        {
            return pluginPath;
        }

        string? pathEnv = Environment.GetEnvironmentVariable("PATH");
        if (pathEnv is not null)
        {
            foreach (string dir in pathEnv.Split(Path.PathSeparator))
            {
                try
                {
                    string candidate = Path.Combine(dir.Trim(), executableName);
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
                catch
                {
                }
            }
        }

        return pluginPath;
    }
}
