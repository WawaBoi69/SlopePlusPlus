using UnityEngine;

public class manualBitsExplode : MonoBehaviour
{
	public bitsReference bits;

	public void expload()
	{
		for (int i = 0; i < bits.bits.Length; i++)
		{
			bits.bits[i].AddExplosionForce(100f, base.transform.position, 20f, 2f, ForceMode.Force);
		}
	}
}
