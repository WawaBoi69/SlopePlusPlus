using GameCenter;
using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory("GameCenter")]
	[Tooltip("Connect to the Game Center")]
	[HelpUrl("https://hutonggames.fogbugz.com/default.asp?W995")]
	public class GameCenterConnect : FsmStateAction
	{
		[ActionSection("Result")]
		[UIHint(UIHint.Variable)]
		[Tooltip("Is the user online")]
		public FsmBool online;

		[Tooltip("Event sent if the user is or when he will become online.")]
		public FsmEvent connectionIsOnlineEvent;

		[Tooltip("Event sent if the user is offline or when he will become offline.")]
		public FsmEvent connectionIsOfflineEvent;

		public override void Reset()
		{
			connectionIsOnlineEvent = null;
			connectionIsOfflineEvent = null;
		}

		public override void OnEnter()
		{
			Service.ConnectionState += GameCenter_ConnectionState;
			Debug.Log("GameCenterConnect: IsAuthenticated:" + Service.IsAuthenticated + " IsAvailable:" + Service.IsAvailable);
			if (!Service.IsAuthenticated)
			{
				Service.Authenticate();
			}
			else
			{
				base.Fsm.Event(connectionIsOnlineEvent);
				Finish();
			}
			if (connectionIsOnlineEvent == null && connectionIsOfflineEvent == null)
			{
				Finish();
			}
		}

		public override void OnUpdate()
		{
		}

		private void GameCenter_ConnectionState(bool _online)
		{
			Debug.Log(string.Format("{0} player is {1}", Service.PlayerAlias, _online ? "online" : "offline"));
			if (_online)
			{
				base.Fsm.Event(connectionIsOnlineEvent);
			}
			else
			{
				base.Fsm.Event(connectionIsOfflineEvent);
			}
			Finish();
		}

		public override void OnExit()
		{
			Service.ConnectionState -= GameCenter_ConnectionState;
		}
	}
}
