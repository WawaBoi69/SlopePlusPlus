using UnityEngine;

public class Seed : MonoBehaviour
{
	public bool used;

	public virtual string Indicator
	{
		get
		{
			return "";
		}
	}

	public virtual string[] Triggers
	{
		get
		{
			return new string[0];
		}
	}

	public virtual bool Illegitimate
	{
		get
		{
			return true;
		}
	}

	public virtual void Setup()
	{
		used = true;
		recorder.singleton.specialText = Indicator;
	}

	public virtual void Cleanup()
	{
		used = false;
	}
}
