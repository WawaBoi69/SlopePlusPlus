using UnityEngine;
using UnityEngine.UI;

public class setTextToVersion : MonoBehaviour
{
	private void Start()
	{
		base.gameObject.GetComponent<Text>().text = VERSION_INFORMATION.VersionNum;
	}
}
