using GameCenter;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Resets the achievements")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W1000")]
	public class GameCenterResetAchievements : FsmStateAction
	{
		public override void OnEnter()
		{
			Service.ResetAchievements();
			Finish();
		}
	}
}
