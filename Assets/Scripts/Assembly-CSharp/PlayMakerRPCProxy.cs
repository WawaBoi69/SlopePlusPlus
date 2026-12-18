using UnityEngine;

[AddComponentMenu("PlayMaker/Misc/RPC Proxy")]
public class PlayMakerRPCProxy : MonoBehaviour
{
	public PlayMakerFSM[] fsms;

	public void Reset()
	{
		fsms = GetComponents<PlayMakerFSM>();
	}

	public void ForwardEvent(string eventName)
	{
		PlayMakerFSM[] array = fsms;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SendEvent(eventName);
		}
	}
}
