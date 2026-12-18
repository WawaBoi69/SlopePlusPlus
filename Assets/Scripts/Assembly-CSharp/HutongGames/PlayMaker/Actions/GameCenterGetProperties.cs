using GameCenter;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Get Player properties")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W996")]
	public class GameCenterGetProperties : FsmStateAction
	{
		[Tooltip("The player Alias")]
		[UIHint(UIHint.Variable)]
		public FsmString playerAlias;

		[Tooltip("The player ID")]
		[UIHint(UIHint.Variable)]
		public FsmString playerID;

		[Tooltip("Is GameCenter available")]
		[UIHint(UIHint.Variable)]
		public FsmBool isAvailable;

		[Tooltip("Is player authenticated")]
		[UIHint(UIHint.Variable)]
		public FsmBool isAuthenticated;

		public override void Reset()
		{
			playerAlias = null;
			playerID = null;
			isAvailable = null;
			isAuthenticated = null;
		}

		public override void OnEnter()
		{
			playerID.Value = Service.PlayerID;
			playerAlias.Value = Service.PlayerAlias;
			isAuthenticated.Value = Service.IsAuthenticated;
			isAvailable.Value = Service.IsAvailable;
			Finish();
		}
	}
}
