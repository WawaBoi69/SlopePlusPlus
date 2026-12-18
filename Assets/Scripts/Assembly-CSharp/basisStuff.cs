using UnityEngine;

public class basisStuff : MonoBehaviour
{
	public Transform basis;

	public Transform point;

	private void Start()
	{
	}

	private void Update()
	{
		MonoBehaviour.print(basis.InverseTransformDirection(point.position));
	}
}
