using UnityEngine;
using UnityEngine.UI;

public class FullscreenHandler : MonoBehaviour
{
	public Text FullScreenTxt;

	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && Application.platform != RuntimePlatform.WebGLPlayer)
		{
			Screen.fullScreen = FullScreenTxt.text == "L";
		}
	}
}
