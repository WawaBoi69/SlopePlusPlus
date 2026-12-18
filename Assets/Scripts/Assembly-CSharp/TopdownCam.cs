using UnityEngine;

public class TopdownCam : MonoBehaviour
{
	public Transform sphere;

	public float UpOffset;

	public float ForwardOffset;

	private void Update()
	{
		base.transform.position = sphere.position + new Vector3(0f, UpOffset, ForwardOffset);
	}
}
