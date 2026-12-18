using UnityEngine;

public class Seed_Cope : Seed
{
	public GameObject Sphere;

	public Mesh SphereMesh;

	public Material SphereMaterial;

	public Mesh CubeMesh;

	public Material CubeMaterial;

	public override string Indicator
	{
		get
		{
			return "cope";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "cope" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		Sphere.GetComponent<MeshFilter>().mesh = CubeMesh;
		Sphere.GetComponent<SphereCollider>().enabled = false;
		Sphere.GetComponent<BoxCollider>().enabled = true;
		Sphere.GetComponent<MeshRenderer>().material = CubeMaterial;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		Sphere.GetComponent<MeshFilter>().mesh = SphereMesh;
		Sphere.GetComponent<SphereCollider>().enabled = true;
		Sphere.GetComponent<BoxCollider>().enabled = false;
		Sphere.GetComponent<MeshRenderer>().material = SphereMaterial;
	}
}
