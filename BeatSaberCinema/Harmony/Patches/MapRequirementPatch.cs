using System;
using HarmonyLib;
using JetBrains.Annotations;
using SongCore;

// ReSharper disable InconsistentNaming

namespace BeatSaberCinema.Patches
{
	[HarmonyAfter("com.kyle1413.BeatSaber.SongCore")]
	[HarmonyPatch(typeof(StandardLevelDetailView), nameof(StandardLevelDetailView.CheckIfBeatmapLevelDataExists))]
	[UsedImplicitly]
	public class StandardLevelDetailViewRefreshContent
	{
		[UsedImplicitly]
		private static void Postfix(StandardLevelDetailView __instance)
		{
			try
			{
				if (PlaybackController.Instance.VideoConfig == null)
				{
					return;
				}

				if (__instance._beatmapLevel.hasPrecalculatedData)
				{
					return;
				}

				// GetCustomLevelHash was renamed to ComputeCustomLevelHash in SongCore 3.16+
				var hash = SongCore.Utilities.Hashing.ComputeCustomLevelHash(__instance._beatmapLevel);
				var songData = Collections.GetCustomLevelSongData(hash);
				if (songData == null)
				{
					return;
				}

				// GetCustomLevelSongDifficultyData takes only BeatmapKey (SongCore 3.16+)
				var diffData = Collections.GetCustomLevelSongDifficultyData(__instance.beatmapKey);
				Events.SetSongData(songData, diffData);

				if (diffData?.HasCinemaRequirement() != true)
				{
					return;
				}

				if (PlaybackController.Instance.VideoConfig?.IsPlayable == true || PlaybackController.Instance.VideoConfig?.forceEnvironmentModifications == true)
				{
					Log.Debug("Requirement fulfilled");
					return;
				}

				Log.Info("Cinema requirement not met for " + __instance._beatmapLevel.songName);
				__instance._actionButton.interactable = false;
				__instance._practiceButton.interactable = false;
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
		}
	}
}
