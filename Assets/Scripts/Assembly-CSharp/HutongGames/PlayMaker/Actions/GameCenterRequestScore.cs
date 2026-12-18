using GameCenter;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Request the score of a given player from the Game Center")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W999")]
	public class GameCenterRequestScore : FsmStateAction
	{
		[Tooltip("The player ID to request score from")]
		public FsmString playerID;

		[Tooltip("The category to get the score from")]
		public FsmString categoryID;

		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		[Tooltip("Error is any")]
		public FsmString error;

		[UIHint(UIHint.Variable)]
		[Tooltip("The score")]
		public FsmInt score;

		[Tooltip("Event sent when score is received")]
		public FsmEvent scoreReceivedEvent;

		[Tooltip("Event sent when score request failed")]
		public FsmEvent scoreFailedEvent;

		public override void Reset()
		{
			playerID = null;
			categoryID = null;
			score = null;
			scoreReceivedEvent = null;
			scoreFailedEvent = null;
		}

		public override void OnEnter()
		{
			Service.ResponseScoresSuccess += GameCenter_ResponseScoresSuccess;
			Service.ResponseScoresFailed += GameCenter_ResponseScoresFailed;
			Service.RequestScores(playerID.Value, categoryID.Value);
		}

		private void GameCenter_ResponseScoresSuccess(string _playerID, long _scores, string _categoryID)
		{
			if (_playerID == playerID.Value && categoryID.Value == _categoryID)
			{
				Debug.Log(string.Format("{0} player has {1} scores in category {2}", _playerID, _scores, _categoryID));
				score.Value = (int)_scores;
				base.Fsm.Event(scoreReceivedEvent);
				Finish();
			}
		}

		private void GameCenter_ResponseScoresFailed(string _playerID, string _error, string _categoryID)
		{
			if (_playerID == playerID.Value && categoryID.Value == _categoryID)
			{
				Debug.LogError(string.Format("Can't retrieve scores for player {0} from table {1}: {2}", _playerID, _categoryID, _error));
				error.Value = _error;
				base.Fsm.Event(scoreFailedEvent);
				Finish();
			}
		}

		public override void OnExit()
		{
			Service.ResponseScoresSuccess -= GameCenter_ResponseScoresSuccess;
			Service.ResponseScoresFailed -= GameCenter_ResponseScoresFailed;
		}
	}
}
