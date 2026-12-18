using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class DEBUGMenu : MonoBehaviour
{
	public Rigidbody rb;

	public PlayMakerFSM speedmanager;

	public Text display;

	private FsmFloat left;

	private FsmFloat right;

	private FsmFloat yf;

	private FsmFloat zf;

	private void Start()
	{
		if (rb == null)
		{
			rb = GetComponent<Rigidbody>();
		}
		left = FsmVariables.GlobalVariables.FindFsmFloat("SteerForceLeft");
		right = FsmVariables.GlobalVariables.FindFsmFloat("SteerForceRight");
		yf = speedmanager.FsmVariables.GetFsmFloat("yforce");
		zf = speedmanager.FsmVariables.GetFsmFloat("zforce");
	}

	private void Update()
	{
		Vector3 velocity = rb.velocity;
		display.text = "X Vel: " + rb.velocity.x.ToString("F2") + "\nY Vel: " + rb.velocity.y.ToString("F2") + "\nZ Vel: " + rb.velocity.z.ToString("F2") + "\n\nX Pos: " + rb.transform.position.x.ToString("F2") + "\nY Pos: " + rb.transform.position.y.ToString("F2") + "\nZ Pos: " + rb.transform.position.z.ToString("F2") + "\n\nSTR L: " + left.Value + "\nSTR R: " + right.Value + "\n\nY FORCE: " + yf.Value + "\nZ FORCE: " + zf.Value + "\n\nTDISTANCE: " + PlayerPrefs.GetFloat("TotalDistance") + "\nSTDISTANCE: " + PlayerPrefs.GetFloat("Seeded-TotalDistance") + "\nCTDISTANCE: " + PlayerPrefs.GetFloat("Custom-TotalDistance");
	}
}
