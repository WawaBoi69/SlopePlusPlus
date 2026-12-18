using HutongGames.PlayMaker;
using UnityEngine;

public class InputHandler : MonoBehaviour
{
	[SerializeField]
	public Rigidbody rb;

	public float sens = 1f;

	private FsmFloat left;

	private FsmFloat right;

	private void Start()
	{
		left = FsmVariables.GlobalVariables.FindFsmFloat("SteerForceLeft");
		right = FsmVariables.GlobalVariables.FindFsmFloat("SteerForceRight");
	}

	private void FixedUpdate()
	{
		float axisRaw = Input.GetAxisRaw("Horizontal");
		rb.AddForce(new Vector3((axisRaw == 0f) ? 0f : ((axisRaw != -1f) ? right.Value : left.Value), 0f, 0f) * sens);
	}
}
