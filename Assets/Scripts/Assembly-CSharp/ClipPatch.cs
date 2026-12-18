using UnityEngine;

public class ClipPatch : MonoBehaviour
{
	[SerializeField]
	public Transform sphere;

	[SerializeField]
	public LayerMask PlayerMask;

	private Rigidbody body;

	[SerializeField]
	public bool LogRayResults;

	private Vector3 previous_position;

	private Vector3 previousVelocity;

	private LayerMask RayMask;

	private float scale_delta;

	private void Start()
	{
		body = sphere.GetComponent<Rigidbody>();
		previous_position = sphere.position;
		previousVelocity = body.velocity;
		scale_delta = sphere.localScale.x / 2f;
		RayMask = -1 ^ (int)PlayerMask;
	}

	private void FixedUpdate()
	{
		Vector3 position = sphere.position;
		Vector3 vector = position - previous_position;
		float num = Vector3.Distance(position, previous_position);
		num += scale_delta;
		Vector3 normalized = vector.normalized;
		RaycastHit hitInfo;
		if (Physics.Raycast(previous_position, normalized, out hitInfo, num, RayMask, QueryTriggerInteraction.Ignore) && Vector3.Distance(hitInfo.point, previous_position) <= num)
		{
			if (!hitInfo.collider || hitInfo.collider.isTrigger)
			{
				if (LogRayResults)
				{
					Debug.Log("No Collider / Trigger. Ignored");
				}
			}
			else if (Physics.GetIgnoreLayerCollision(4, hitInfo.collider.gameObject.layer))
			{
				if (LogRayResults)
				{
					Debug.Log("Layers don't have collision. Ignored");
				}
			}
			else if (!hitInfo.collider.isTrigger)
			{
				if (LogRayResults)
				{
					Debug.Log("Collider: \"" + hitInfo.collider.gameObject.name + "\" Detected Within Path. Repositioning...");
				}
				sphere.position = hitInfo.point - normalized * scale_delta;
				hitInfo.collider.gameObject.name.Contains("obsticle");
			}
			previous_position = sphere.position;
			previousVelocity = body.velocity;
		}
		else
		{
			previous_position = sphere.position;
			previousVelocity = body.velocity;
		}
	}
}
