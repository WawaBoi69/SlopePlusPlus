using UnityEngine;

public class forceOff : MonoBehaviour
{
	public MeshRenderer player;

	public GameObject[] mustBeOff;

	private void Start()
	{
	}

	private void Update()
	{
		if (player.enabled)
		{
			return;
		}
		for (int i = 0; i < mustBeOff.Length; i++)
		{
			if (mustBeOff[i].activeInHierarchy)
			{
				base.gameObject.SetActive(false);
				break;
			}
		}
	}
}
