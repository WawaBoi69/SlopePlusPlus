using GameCenter;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Report a score to the Game Center")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W998")]
	public class GameCenterReportScore : FsmStateAction
	{
		[RequiredField]
		[Tooltip("The category ID")]
		public FsmString categoryID;

		[RequiredField]
		[Tooltip("The score")]
		public FsmInt score;

		public override void Reset()
		{
			categoryID = null;
			score = null;
		}

		public override void OnEnter()
		{
			Service.ReportScore(score.Value, categoryID.Value);
			Finish();
		}
	}
}
