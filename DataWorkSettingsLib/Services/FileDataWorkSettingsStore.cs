using System.Text.Json;
using IKP.Client.DataWork.Interfaces;
using IKP.Client.DataWork.Models;

namespace IKP.Client.DataWork.Services;

/// <summary>
/// Stores the parameters of the work with the data in a file of the local file system.
/// </summary>
public sealed class FileDataWorkSettingsStore : IDataWorkSettingsStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly string path;

    /// <summary>
    /// Initializes a new instance of the <see cref="FileDataWorkSettingsStore"/> class.
    /// </summary>
    /// <param name="path">The path of the file with the parameters.</param>
    public FileDataWorkSettingsStore(string path)
    {
        this.path = path;
    }

    /// <inheritdoc />
    public DataWorkSettings Load()
    {
        try
        {
            if (!File.Exists(path)) return new DataWorkSettings();

            string content = File.ReadAllText(path);

            return JsonSerializer.Deserialize<DataWorkSettings>(content, SerializerOptions) ?? new DataWorkSettings();
        }
        catch (Exception exception) when (exception is IOException or JsonException or UnauthorizedAccessException)
        {
            return new DataWorkSettings();
        }
    }

    /// <inheritdoc />
    public void Save(DataWorkSettings settings)
    {
        string? directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        File.WriteAllText(path, JsonSerializer.Serialize(settings, SerializerOptions));
    }
}
