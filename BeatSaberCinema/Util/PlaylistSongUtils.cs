// BeatSaberPlaylistsLib is an optional dependency for reading video configs embedded
// in playlist files. Since it's not installed, all methods return safe no-op defaults.
// The InstalledMods.BeatSaberPlaylistsLib flag will be false at runtime, so these
// methods are never called anyway.

namespace BeatSaberCinema
{
	public static class PlaylistSongUtils
	{
		public static bool IsPlaylistLevel(this BeatmapLevel? beatmapLevel) => false;

		public static BeatmapLevel? GetLevelFromPlaylistIfAvailable(this BeatmapLevel? beatmapLevel) => beatmapLevel;

		public static bool TryGetPlaylistLevelConfig(this BeatmapLevel? beatmapLevel, string levelPath, out VideoConfig? videoConfig)
		{
			videoConfig = null;
			return false;
		}
	}
}
