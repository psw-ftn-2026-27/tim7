using Exploration.Application;

namespace Exploration.Infrastructure.Speech;

// Keeps the narration MP3 files in the module's own folder, outside ImageStorage:Folder, so Host.Api never serves them
// as static files. The only way to a file is the module's endpoint, which checks who may listen.
internal sealed class ExplorationAudioStore : IAudioStore
{
    // Relative to the working directory, as the image folder is; created on the first save.
    private static readonly string Folder = Path.GetFullPath(Path.Combine("audio", "exploration"));

    // The file name is generated here and never taken from the user.
    public async Task<string> SaveAsync(byte[] content)
    {
        Directory.CreateDirectory(Folder);
        var file = $"{Guid.NewGuid()}.mp3";
        await File.WriteAllBytesAsync(Path.Combine(Folder, file), content);
        return file;
    }

    public Task<byte[]> ReadAsync(string file)
    {
        return File.ReadAllBytesAsync(ToPath(file));
    }

    // A file that is already gone is not an error.
    public void Delete(string file)
    {
        File.Delete(ToPath(file));
    }

    private static string ToPath(string file) => Path.Combine(Folder, Path.GetFileName(file));
}
