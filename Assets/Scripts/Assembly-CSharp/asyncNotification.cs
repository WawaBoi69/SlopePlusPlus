using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public class asyncNotification : MonoBehaviour
{
	public static asyncNotification singleton;

	public GameObject saveObject;

	private int savingActions;

	private List<Task> tasks = new List<Task>();

	private void Update()
	{
	}

	public void registerSaveAction()
	{
		savingActions++;
		saveObject.SetActive(true);
	}

	public void unregisterSaveAction()
	{
		savingActions--;
		if (savingActions < 0)
		{
			Debug.LogError("Negative saving actions (You unregistered an action twice)");
		}
		if (savingActions == 0)
		{
			saveObject.SetActive(false);
		}
	}

	public void debugAddTask(Task t)
	{
		tasks.Add(t);
	}
}
