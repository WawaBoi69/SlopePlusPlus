using UnityEngine;

public class Freecam : MonoBehaviour
{
	public Transform cam;

	public float moveSpeed;

	public float fastCamMult;

	public float rotSpeed;

	public static Freecam singleton;

	private Quaternion originalRotation;

	private Vector3 previousMousePosition;

	[HideInInspector]
	public bool moving;

	private void Start()
	{
		singleton = this;
		previousMousePosition = Input.mousePosition;
	}

	private void Update()
	{
		if (moving)
		{
			moveCam();
			if (Input.GetMouseButton(1))
			{
				rotateCam(Input.mousePosition - previousMousePosition);
			}
		}
		previousMousePosition = Input.mousePosition;
	}

	private void moveCam()
	{
		float num = moveSpeed;
		if (Input.GetKey(KeyCode.LeftShift))
		{
			num *= fastCamMult;
		}
		float num2 = 0f;
		if (Input.GetKey(KeyCode.E))
		{
			num2++;
		}
		if (Input.GetKey(KeyCode.Q))
		{
			num2--;
		}
		new Vector3(0f, num2 * num * Time.deltaTime, 0f);
		Vector3 vector = cam.TransformDirection(Vector3.forward) * Input.GetAxis("Vertical") * num * Time.deltaTime;
		Vector3 vector2 = cam.TransformDirection(Vector3.right) * Input.GetAxis("Horizontal") * num * Time.deltaTime;
		Vector3 vector3 = vector + vector2;
		if (num2 != 0f)
		{
			vector3 = new Vector3(vector3.x, num2 * num * Time.deltaTime, vector3.z);
		}
		cam.position += vector3;
	}

	private void rotateCam(Vector3 mouseDelta)
	{
		cam.Rotate(Vector3.up * mouseDelta.x * Time.deltaTime * rotSpeed, Space.World);
		cam.Rotate(-Vector3.right * mouseDelta.y * Time.deltaTime * rotSpeed);
	}

	public void startFreeCam()
	{
		originalRotation = cam.rotation;
		moving = true;
	}

	public void endFreeCam()
	{
		if (moving)
		{
			moving = false;
			cam.rotation = originalRotation;
			playback.singleton.resetCamera();
		}
	}
}
