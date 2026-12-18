using UnityEngine;

public class FPSCam : MonoBehaviour
{
	public Transform sphere;

	public float sensitivity = 5f;

	private float rotationY;

	private float rotationX;

	private void Update()
	{
		base.transform.position = sphere.position;
		float num = Input.GetAxis("Mouse X") * sensitivity;
		float num2 = Input.GetAxis("Mouse Y") * sensitivity;
		rotationY += num;
		rotationY = Mathf.Clamp(rotationY, -45f, 45f);
		rotationX -= num2;
		rotationX = Mathf.Clamp(rotationX, 0f, 135f);
		base.transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);
	}
}
