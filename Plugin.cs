using BepInEx;
using BepInEx.Logging;
using ComputerysModdingUtilities;
using ChatCommands;
using ChatCommands.Attributes;

[assembly: StraftatMod(isVanillaCompatible: false)]

namespace MatchControls;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
        
    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;
        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");

				CommandRegistry.RegisterCommandsFromAssembly();
    }

		[Command("resetpointscores", "Reset all team point scores.")]
		public static void ResetPointScores()
		{
			ScoreManager.Instance.ResetScores();
		}

		[Command("resetround", "Resets the current round.")]
		public static void ResetRound()
		{
			ScoreManager.Instance.ResetRound();
		}

		[Command("addpoints", "Adds an amount of points to a team.")]
		public static void AddPoints(int teamId, int amount)
		{
			ScoreManager.Instance.AddPoints(teamId, amount);
		}

		[Command("setrequiredroundscore", "Sets the round score required to win.")]
		public static void SetRequiredRoundScore(int amount)
		{
			ScoreManager.Instance.RoundScoreRequiredToWin = amount;
		}
}
