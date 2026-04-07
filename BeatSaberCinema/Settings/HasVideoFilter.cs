using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BeatSaberCinema
{
	// BetterSongList filter - uses late binding via reflection to avoid compile-time
	// dependency on BSL's internal API, which changed between versions.
	public class HasVideoFilter
	{
		public bool isReady => true;
		public string name => "Cinema";
		public bool visible => Plugin.Enabled && SettingsStore.Instance.PluginEnabled;

		public bool GetValueFor(BeatmapLevel level)
		{
			return VideoLoader.MapsWithVideo.TryGetValue(level.levelID, out _);
		}

		public Task Prepare(CancellationToken cancelToken)
		{
			return Task.CompletedTask;
		}

		public void ContextSwitch(object levelCategory, object? playlist)
		{
			//Not needed
		}

		/// <summary>
		/// Registers this filter with BetterSongList via reflection so we don't need
		/// a compile-time reference to BSL's versioned interfaces.
		/// </summary>
		public static bool TryRegister()
		{
			try
			{
				var bslAssembly = AppDomain.CurrentDomain.GetAssemblies()
					.FirstOrDefault(a => a.GetName().Name == "BetterSongList");
				if (bslAssembly == null) return false;

				// Try new API first (v0.4+): FilterMethods.Register(IFilter)
				var filterMethodsType = bslAssembly.GetType("BetterSongList.FilterMethods");
				if (filterMethodsType == null) return false;

				var registerMethod = filterMethodsType.GetMethod("Register",
					System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public);
				if (registerMethod == null) return false;

				var filter = new HasVideoFilter();
				registerMethod.Invoke(null, new object[] { filter });
				return true;
			}
			catch (Exception e)
			{
				Log.Warn($"Failed to register BetterSongList filter: {e.Message}");
				return false;
			}
		}
	}
}
