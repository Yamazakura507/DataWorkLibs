using IKP.Client.Api.Models.Requests.Query;
using IKP.Client.DataWork.Interfaces;
using IKP.Client.DataWork.Models;
using PagingLib.Enums;
using PagingLib.Models;

namespace IKP.Client.DataWork.Services;

/// <summary>
/// Keeps the parameters of the work of the client with the data of the lists and builds the
/// queries of the universal API from them.
/// </summary>
public sealed class DataWorkSettingsService(IDataWorkSettingsStore store)
{
    /// <summary>
    /// Gets the current parameters of the work with the data.
    /// </summary>
    public DataWorkSettings Settings { get; private set; } = store.Load();

    /// <summary>
    /// Gets the settings of the pagination that are used by the lists of the client.
    /// </summary>
    public PaginationSettings PaginationSettings => new() { PageSize = Math.Max(1, Settings.PageSize) };

    /// <summary>
    /// Gets the settings of the hot scrolling that are used by the lists of the client.
    /// </summary>
    public HotScrollSettings HotScrollSettings => new()
    {
        InitialBatchSize = Math.Max(1, Settings.PageSize),
        BatchSize = Math.Max(1, Settings.HotScrollBatchSize),
        PrefetchDistance = Math.Max(0d, Settings.HotScrollPrefetchDistance)
    };

    /// <summary>
    /// Gets the mode of the lists of the client.
    /// </summary>
    public PagingMode ListMode => Settings.ListMode;

    /// <summary>
    /// Applies the given changes to the parameters and stores them.
    /// </summary>
    /// <param name="configure">The action that changes the parameters.</param>
    public void Update(Action<DataWorkSettings> configure)
    {
        DataWorkSettings settings = store.Load();

        configure(settings);

        Normalize(settings);

        store.Save(settings);

        Settings = settings;
    }

    /// <summary>
    /// Restores the default parameters and stores them.
    /// </summary>
    public void Reset() => Update(_ => { });

    /// <summary>
    /// Builds the request of the universal query from the current parameters.
    /// </summary>
    /// <param name="page">The one-based number of the requested page.</param>
    /// <param name="searchText">The searched text.</param>
    /// <param name="searchFields">The fields that are searched.</param>
    /// <param name="sortField">The field that is sorted, or the default field when it is not set.</param>
    /// <param name="sortDescending">The direction of the sorting, or the default direction when it is not set.</param>
    /// <returns>The request of the query.</returns>
    public UniversalQueryRequest CreateQuery(
        int page = 1,
        string? searchText = null,
        IEnumerable<string>? searchFields = null,
        string? sortField = null,
        bool? sortDescending = null)
    {
        UniversalQueryRequest request = new()
        {
            Page = Math.Max(1, page),
            PageSize = Math.Max(1, Settings.PageSize)
        };

        if (!string.IsNullOrWhiteSpace(searchText) && Settings.SearchOnServer)
        {
            request.Search = new UniversalSearchRequest
            {
                Text = searchText,
                Fields = [.. searchFields ?? []]
            };
        }

        string? effectiveSortField = sortField ?? Settings.DefaultSortField;

        if (!string.IsNullOrWhiteSpace(effectiveSortField))
        {
            request.Sorts.Add(new UniversalSortRequest
            {
                Field = effectiveSortField,
                Descending = sortDescending ?? Settings.DefaultSortDescending
            });
        }

        return request;
    }

    private static void Normalize(DataWorkSettings settings)
    {
        settings.PageSize = Math.Clamp(settings.PageSize, 5, 500);
        settings.HotScrollBatchSize = Math.Clamp(settings.HotScrollBatchSize, 5, 200);
        settings.HotScrollPrefetchDistance = Math.Clamp(settings.HotScrollPrefetchDistance, 0d, 2000d);
        settings.SearchDebounceMilliseconds = Math.Clamp(settings.SearchDebounceMilliseconds, 0, 5000);
    }
}
