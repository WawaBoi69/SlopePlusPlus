using UnityEngine;

public class doubleDeathBandaidFix : MonoBehaviour
{
	public static doubleDeathBandaidFix singleton;

	private void OnEnable()
	{
		singleton = this;
	}

	private void OnDisable()
	{
		if (singleton == this)
		{
			singleton = null;
		}
	}
}
