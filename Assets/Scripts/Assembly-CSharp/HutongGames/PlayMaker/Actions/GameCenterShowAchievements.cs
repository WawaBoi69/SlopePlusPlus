using GameCenter;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Show to the Game Center Achievements interface")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W1001")]
	public class GameCenterShowAchievements : FsmStateAction
	{
		public override void OnEnter()
		{
			Service.ShowAchievements();
			Finish();
		}
	}
}
