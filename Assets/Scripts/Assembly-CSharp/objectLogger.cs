using UnityEngine;

public class objectLogger : MonoBehaviour
{
	public int ID;

	public bool dynamic;

	private recorder rec;

	private int index = -1;

	private void Start()
	{
		if (playback.singleton.running && dynamic)
		{
			if ((bool)base.gameObject.GetComponent<Animator>())
			{
				base.gameObject.GetComponent<Animator>().enabled = false;
			}
			if ((bool)base.gameObject.GetComponent<PlayMakerFSM>())
			{
				base.gameObject.GetComponent<PlayMakerFSM>().enabled = false;
			}
		}
		else
		{
			rec = recorder.singleton;
			if (ID != 19)
			{
				index = recorder.singleton.initializeObject(dynamic, ID, this);
			}
			else if (base.gameObject.GetComponent<MeshRenderer>().enabled)
			{
				index = recorder.singleton.initializeObject(dynamic, ID, this);
			}
		}
	}

	public void despawn()
	{
		if (!playback.singleton.running)
		{
			recorder.singleton.setEndFrame(index, dynamic);
			recorder.singleton.unregisterDynamic(this);
		}
	}

	public void promptFrame()
	{
		if (!playback.singleton.running)
		{
			recorder.singleton.addDynamicFrame(index, base.transform.position);
		}
	}
}
