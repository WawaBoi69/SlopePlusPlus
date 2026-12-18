using System.Collections.Generic;
using UnityEngine;

public static class replayTrailMesh
{
	private static float MAXCONST = 200f / 255f;

	public static Mesh createMesh(List<Vector3> positions, float halfWidth, Vector3 camPosition)
	{
		Vector3[] array = new Vector3[positions.Count * 2];
		for (int i = 0; i < positions.Count; i++)
		{
			Vector3 normalized = (camPosition - positions[i]).normalized;
			Vector3 rhs = Vector3.forward;
			if (i < positions.Count - 1)
			{
				rhs = (positions[i + 1] - positions[i]).normalized;
			}
			Vector3 normalized2 = Vector3.Cross(normalized, rhs).normalized;
			array[2 * i] = positions[i] + normalized2 * halfWidth;
			array[2 * i + 1] = positions[i] - normalized2 * halfWidth;
		}
		Vector2[] array2 = new Vector2[positions.Count * 2];
		float num = MAXCONST / (float)positions.Count;
		for (int j = 0; j < array2.Length - 1; j += 2)
		{
			float x = (float)(j / 2) * num;
			array2[j] = new Vector2(x, 0f);
			array2[j + 1] = array2[j];
		}
		int[] array3 = new int[3 * array.Length - 6];
		for (int k = 0; k < array.Length - 2; k += 2)
		{
			int num2 = k * 3;
			array3[num2] = k;
			array3[num2 + 1] = k + 1;
			array3[num2 + 2] = k + 2;
			array3[num2 + 3] = k + 1;
			array3[num2 + 4] = k + 3;
			array3[num2 + 5] = k + 2;
		}
		return new Mesh
		{
			vertices = array,
			uv = array2,
			triangles = array3
		};
	}
}
