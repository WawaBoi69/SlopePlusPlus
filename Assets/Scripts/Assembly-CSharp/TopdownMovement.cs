using HutongGames.PlayMaker;
using UnityEngine;

public class TopdownMovement : MonoBehaviour
{
	[SerializeField]
	public Rigidbody rb;

	public InputHandler inputHandler;

	private FsmFloat left;

	private FsmFloat right;

	private void Start()
	{
		left = FsmVariables.GlobalVariables.FindFsmFloat("SteerForceLeft");
		right = FsmVariables.GlobalVariables.FindFsmFloat("SteerForceRight");
	}

	private void FixedUpdate()
	{
		if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
		{
			rb.AddForce(new Vector3(left.Value, 0f, 0f) * inputHandler.sens);
		}
		if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
		{
			rb.AddForce(new Vector3(right.Value, 0f, 0f) * inputHandler.sens);
		}
	}
}
