using System.IO;
using Microsoft.Extensions.Logging;
using RLOverlay.Core.Lobby;
using RLOverlay.Core.Players;

namespace RLOverlay.App.Services;

/// <summary>
/// The last players shown in the lobby, newest first, behind the history screen (Ctrl+H); saved to <c>history.json</c>
/// in the favourites' format. UI thread only.
/// </summary>
internal sealed class HistoryService(FavouritesStore store, ILogger<HistoryService> logger)
{
    public const int MaxPlayers = 30;

    private readonly FavouriteList _list = store.Load();

    public IReadOnlyList<FavouritePlayer> Players => _list.Players;

    /// <summary>A player joined the lobby. Those without a tracker.gg profile (bots, split-screen guests) aren't kept.</summary>
    public void Add(LobbyPlayer player)
    {
        if (_list.MoveToTop(player.Id, DateTime.UtcNow, MaxPlayers))
        {
            Save();
        }
    }

    /// <summary>A player in the lobby now has another name (one the game first showed censored, say): kept under it.</summary>
    public void Seen(LobbyPlayer player)
    {
        if (_list.Rename(player.Id))
        {
            Save();
        }
    }

    private void Save()
    {
        try
        {
            store.Save(_list);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            logger.LogWarning("Could not save the history to {Path}: {Error}", store.FilePath, ex.Message);
        }
    }
}
