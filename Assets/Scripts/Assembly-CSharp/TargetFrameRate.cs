using HutongGames.PlayMaker;
using UnityEngine;

[ActionCategory(ActionCategory.Device)]
public class TargetFrameRate : FsmStateAction
{
	[RequiredField]
	public FsmInt intValue;

	public override void Reset()
	{
		intValue = 30;
	}

	public override void OnEnter()
	{
		Application.targetFrameRate = intValue.Value;
		Finish();
	}
}
