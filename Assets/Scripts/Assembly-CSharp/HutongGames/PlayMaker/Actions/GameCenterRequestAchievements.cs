using GameCenter;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Request achievements")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W1029")]
	public class GameCenterRequestAchievements : FsmStateAction
	{
		public static Achievement[] achievements;

		[Tooltip("The number of achievements received")]
		[UIHint(UIHint.Variable)]
		public FsmInt achievementsCount;

		[Tooltip("The error if any")]
		[UIHint(UIHint.Variable)]
		public FsmString error;

		[Tooltip("Event sent when no achievements are received")]
		public FsmEvent noAchievementsReceivedEvent;

		[Tooltip("Event sent when achievements are received")]
		public FsmEvent achievementsReceivedEvent;

		[Tooltip("Event sent when achievements request failed")]
		public FsmEvent achievementsFailedEvent;

		public override void Reset()
		{
			achievementsCount = null;
			noAchievementsReceivedEvent = null;
			achievementsReceivedEvent = null;
			achievementsFailedEvent = null;
		}

		public override void OnEnter()
		{
			Service.ResponseAchievementsSuccess += GameCenter_ResponseAchievementsSuccess;
			Service.ResponseAchievementsFailed += GameCenter_ResponseAchievementsFailed;
			Service.RequestAchievements();
		}

		private void GameCenter_ResponseAchievementsSuccess(Achievement[] _Achievements)
		{
			achievements = _Achievements;
			achievementsCount.Value = achievements.Length;
			if (achievements.Length == 0)
			{
				base.Fsm.Event(noAchievementsReceivedEvent);
			}
			else
			{
				base.Fsm.Event(achievementsReceivedEvent);
			}
			Finish();
		}

		private void GameCenter_ResponseAchievementsFailed(string _error)
		{
			Debug.LogError(string.Format("Can't retrieve achievement: {0}", _error));
			error.Value = _error;
			base.Fsm.Event(achievementsFailedEvent);
			Finish();
		}

		public override void OnExit()
		{
			Service.ResponseAchievementsSuccess += GameCenter_ResponseAchievementsSuccess;
			Service.ResponseAchievementsFailed += GameCenter_ResponseAchievementsFailed;
		}
	}
}
