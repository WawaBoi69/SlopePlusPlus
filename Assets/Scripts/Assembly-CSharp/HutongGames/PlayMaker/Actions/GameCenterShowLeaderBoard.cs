using GameCenter;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Show to the Game Center Leader Board interface")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W1002")]
	public class GameCenterShowLeaderBoard : FsmStateAction
	{
		public override void OnEnter()
		{
			Service.ShowLeaderboard();
			Finish();
		}
	}
}
