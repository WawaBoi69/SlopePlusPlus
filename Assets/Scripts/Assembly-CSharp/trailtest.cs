using UnityEngine;

public class trailtest : MonoBehaviour
{
	public Transform body;

	private TrailRenderer tr;

	public Vector3[] p;

	public Vector3[] pp;

	private int i;

	private void OnEnable()
	{
		tr = base.gameObject.GetComponent<TrailRenderer>();
		tr.SetPositions(p);
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
		MonoBehaviour.print("E");
	}

	private void onEnable()
	{
		MonoBehaviour.print("F");
	}

	private void Update()
	{
		if (this.i < pp.Length)
		{
			body.position = pp[this.i];
			this.i++;
			return;
		}
		for (int i = 0; i < p.Length; i++)
		{
			tr.SetPosition(tr.positionCount - i - 1, p[i]);
		}
	}
}
