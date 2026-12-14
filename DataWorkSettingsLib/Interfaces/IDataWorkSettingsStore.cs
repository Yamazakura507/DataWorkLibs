using IKP.Client.DataWork.Models;

namespace IKP.Client.DataWork.Interfaces;

/// <summary>
/// Stores the parameters of the work of the client with the data of the lists.
/// </summary>
public interface IDataWorkSettingsStore
{
    /// <summary>
    /// Reads the stored parameters.
    /// </summary>
    /// <returns>The stored parameters or the default values when nothing is stored yet.</returns>
    DataWorkSettings Load();

    /// <summary>
    /// Stores the given parameters.
    /// </summary>
    /// <param name="settings">The parameters of the work with the data.</param>
    void Save(DataWorkSettings settings);
}
