using UnityEngine;

public class enableTracker : MonoBehaviour
{
	private MeshRenderer m;

	private bool e;

	private void OnValidate()
	{
	}

	private void Start()
	{
		long num = 4500000000000000000L;
		long num2 = 4550000000000000000L;
		MonoBehaviour.print((4.525E+18f - (float)num) / ((float)num2 - (float)num));
	}
}
