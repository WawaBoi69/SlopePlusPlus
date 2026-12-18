using GameCenter;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Report achievement to the Game Center")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W997")]
	public class GameCenterReportAchievement : FsmStateAction
	{
		[RequiredField]
		[Tooltip("The achievement ID")]
		public FsmString achievementID;

		[Tooltip("Optional: The achievement percentage.")]
		public FsmFloat percentage;

		public override void Reset()
		{
			achievementID = null;
			percentage = null;
		}

		public override void OnEnter()
		{
			if (!percentage.IsNone)
			{
				Service.ReportAchievement(achievementID.Value, percentage.Value);
			}
			else
			{
				Service.ReportAchievement(achievementID.Value);
			}
			Finish();
		}
	}
}
