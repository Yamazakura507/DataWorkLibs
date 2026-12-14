using PagingLib.Enums;

namespace IKP.Client.DataWork.Models;

/// <summary>
/// Contains the parameters of the work of the client with the data of the lists.
/// </summary>
public sealed class DataWorkSettings
{
    /// <summary>
    /// Gets or sets the mode of the lists of the client.
    /// </summary>
    public PagingMode ListMode { get; set; } = PagingMode.Pagination;

    /// <summary>
    /// Gets or sets the number of the records on one page.
    /// </summary>
    public int PageSize { get; set; } = 25;

    /// <summary>
    /// Gets or sets the number of the records that are added by one load in the hot scrolling mode.
    /// </summary>
    public int HotScrollBatchSize { get; set; } = 20;

    /// <summary>
    /// Gets or sets the distance in device-independent units when the next batch is requested.
    /// </summary>
    public double HotScrollPrefetchDistance { get; set; } = 240d;

    /// <summary>
    /// Gets or sets a value indicating whether the search is executed by the server.
    /// </summary>
    public bool SearchOnServer { get; set; } = true;

    /// <summary>
    /// Gets or sets the delay in milliseconds between the input of the user and the search.
    /// </summary>
    public int SearchDebounceMilliseconds { get; set; } = 300;

    /// <summary>
    /// Gets or sets the field that is sorted by default.
    /// </summary>
    public string? DefaultSortField { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the default sorting is descending.
    /// </summary>
    public bool DefaultSortDescending { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the selection of the user is kept when the list is refreshed.
    /// </summary>
    public bool PreserveSelectionOnRefresh { get; set; } = true;

    /// <summary>
    /// Gets or sets a value indicating whether the lists show the indicator of the loading of the next batch.
    /// </summary>
    public bool ShowHotScrollIndicator { get; set; } = true;
}
