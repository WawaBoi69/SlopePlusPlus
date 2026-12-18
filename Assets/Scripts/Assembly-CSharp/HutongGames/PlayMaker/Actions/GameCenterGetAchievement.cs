using GameCenter;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Get Achievement properties. You must first Request Achievements")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W996")]
	public class GameCenterGetAchievement : FsmStateAction
	{
		[ActionSection("Reference")]
		[Tooltip("By Index: using the index of storage, as they are retrieved. Use this when you iterate through them")]
		public FsmInt byIndex;

		[Tooltip("By title")]
		public FsmString byTitle;

		[Tooltip("By ID")]
		public FsmString byID;

		[ActionSection("Result")]
		[Tooltip("Event sent when achievement is found")]
		public FsmEvent foundEvent;

		[Tooltip("Event sent when achievement is not found")]
		public FsmEvent notFoundEvent;

		[Tooltip("Achievement ID")]
		[UIHint(UIHint.Variable)]
		public FsmString achievementID;

		[Tooltip("Achievement completed percent")]
		[UIHint(UIHint.Variable)]
		public FsmFloat percentComplete;

		[Tooltip("Achievement hidde status")]
		[UIHint(UIHint.Variable)]
		public FsmBool isHidden;

		[Tooltip("Achievement title")]
		[UIHint(UIHint.Variable)]
		public FsmString title;

		[Tooltip("Achievement description")]
		[UIHint(UIHint.Variable)]
		public FsmString description;

		public override void Reset()
		{
			byIndex = null;
			byTitle = null;
			byID = null;
			foundEvent = null;
			notFoundEvent = null;
			achievementID = null;
			percentComplete = null;
			isHidden = null;
			title = null;
			description = null;
		}

		public override void OnEnter()
		{
			Achievement[] achievements = GameCenterRequestAchievements.achievements;
			if (achievements.Length == 0)
			{
				base.Fsm.Event(notFoundEvent);
				Finish();
				return;
			}
			Achievement achievement = null;
			if (!byID.Value.Equals(string.Empty))
			{
				Achievement[] array = achievements;
				foreach (Achievement achievement2 in array)
				{
					if (achievement2.AchievementID.Equals(byID.Value))
					{
						achievement = achievement2;
						break;
					}
				}
			}
			else if (!byTitle.Value.Equals(string.Empty))
			{
				Achievement[] array = achievements;
				foreach (Achievement achievement3 in array)
				{
					if (achievement3.Title.Equals(byTitle.Value))
					{
						achievement = achievement3;
						break;
					}
				}
			}
			else if (byIndex.Value >= 0 && byIndex.Value < achievements.Length)
			{
				achievement = achievements[byIndex.Value];
			}
			else
			{
				Debug.LogWarning("Achievement index out of range");
			}
			if (achievement != null)
			{
				achievementID.Value = achievement.AchievementID;
				percentComplete.Value = (float)achievement.PercentComplete;
				isHidden.Value = achievement.IsHidden;
				title.Value = achievement.Title;
				description.Value = achievement.Description;
				base.Fsm.Event(foundEvent);
			}
			else
			{
				base.Fsm.Event(notFoundEvent);
			}
			Finish();
		}
	}
}
