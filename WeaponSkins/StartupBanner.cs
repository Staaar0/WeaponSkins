using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;

namespace WeaponSkins;

internal static class StartupBanner
{
	private const string GitHub = "https://github.com/Staaar0/WeaponSkins";
	private const string LatestRelease = "https://api.github.com/repos/Staaar0/WeaponSkins/releases/latest";

	private const string Art = """

		
░░╲     ░░╲   ░░░░░░░╲
░░│     ░░│  ░░╱━━━━━╱
░░│     ░░│  ░░│
░░│ ░░╲ ░░│  ╲░░░░░░░╲
░░│░░░░╲░░│   ╲━━━━░░╲
░░░░╱░░░░░│        ░░│
╲░░░╱ ╲░░░╱  ░░░░░░░░╱
 ╲━╱   ╲━╱   ╲━━━━━━╱
""";

	public static void Show(WeaponSkins plugin)
	{
		var logger = plugin.Logger;
		var current = plugin.ModuleVersion;
		var token = plugin.LifetimeToken;
		_ = Task.Run(async () =>
		{
			var latest = await FetchLatest(token);
			if (!token.IsCancellationRequested)
				logger.LogInformation("{Banner}", Text(current, latest));
		});
	}

	internal static string Text(string current, string? latest)
	{
		var text = new StringBuilder(Art);
		text.Append("\n --> Current: ").Append(current);
		if (Version.TryParse(latest, out var newer) && Version.TryParse(current, out var mine) && newer > mine)
			text.Append("\n --> New: ").Append(latest);
		text.Append("\n --> GitHub: ").Append(GitHub).Append('\n');
		return text.ToString();
	}

	private static async Task<string?> FetchLatest(CancellationToken token)
	{
		try
		{
			using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
			http.DefaultRequestHeaders.UserAgent.ParseAdd("WeaponSkins");
			await using var stream = await http.GetStreamAsync(LatestRelease, token);
			using var json = await JsonDocument.ParseAsync(stream, cancellationToken: token);
			return json.RootElement.GetProperty("tag_name").GetString()?.TrimStart('v', 'V');
		}
		catch
		{
			return null;
		}
	}
}
