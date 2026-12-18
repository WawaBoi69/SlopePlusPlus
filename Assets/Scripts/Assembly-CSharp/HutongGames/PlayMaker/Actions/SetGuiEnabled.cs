using UnityEngine;

namespace HutongGames.PlayMaker.Actions
{
	[ActionCategory(ActionCategory.GUI)]
	[Tooltip("Set this value to false to disable all GUI interaction. All controls will be draw semi-transparently, and will not respond to user input.")]
	public class SetGuiEnabled : FsmStateAction
	{
		[RequiredField]
		public FsmBool enabled;

		public override void Reset()
		{
			enabled = true;
		}

		public override void OnGUI()
		{
			GUI.enabled = enabled.Value;
		}
	}
}
