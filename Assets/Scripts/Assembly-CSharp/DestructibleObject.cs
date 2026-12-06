using UnityEngine;

public class DestructibleObject : MonoBehaviour
{
	public GameObject shrapnelPrefab;

	public float lifespan = 10f;

	public float fadeTime = 0.5f;

	protected bool destroyed;

	protected float lifetime;

	protected GameObject[] pieces;

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.L))
		{
			Explode();
		}
		if (!destroyed)
		{
			return;
		}
		lifetime -= Time.deltaTime;
		if (lifetime <= 0f)
		{
			Object.Destroy(base.gameObject);
		}
		else if (lifetime <= fadeTime)
		{
			for (int i = 0; i < pieces.Length; i++)
			{
				Color color = pieces[i].GetComponent<Renderer>().material.color;
				color.a = 1f - (fadeTime - lifetime) / fadeTime;
				pieces[i].GetComponent<Renderer>().material.color = color;
			}
		}
	}

	public virtual void Explode()
	{
		if (destroyed)
		{
			return;
		}
		destroyed = true;
		lifetime = lifespan + fadeTime;
		foreach (Transform item in base.transform)
		{
			MonoBehaviour.print("Name");
		}
		MeshFilter meshFilter = GetComponentInChildren(typeof(MeshFilter)) as MeshFilter;
		Mesh mesh = meshFilter.mesh;
		pieces = new GameObject[mesh.triangles.Length / 3];
		Vector3 localScale = base.transform.localScale;
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		for (int i = 0; i < mesh.triangles.Length; i += 3)
		{
			GameObject gameObject = Object.Instantiate(shrapnelPrefab);
			Mesh mesh2 = (gameObject.GetComponent(typeof(MeshFilter)) as MeshFilter).mesh;
			mesh2.vertices = new Vector3[6]
			{
				mesh.vertices[mesh.triangles[i]],
				mesh.vertices[mesh.triangles[i + 1]],
				mesh.vertices[mesh.triangles[i + 2]],
				mesh.vertices[mesh.triangles[i]] - mesh.normals[mesh.triangles[i]] * 0.15f,
				mesh.vertices[mesh.triangles[i + 1]] - mesh.normals[mesh.triangles[i + 1]] * 0.15f,
				mesh.vertices[mesh.triangles[i + 2]] - mesh.normals[mesh.triangles[i + 2]] * 0.15f
			};
			mesh2.uv = new Vector2[6]
			{
				mesh.uv[mesh.triangles[i]],
				mesh.uv[mesh.triangles[i + 1]],
				mesh.uv[mesh.triangles[i + 2]],
				mesh.uv[mesh.triangles[i]],
				mesh.uv[mesh.triangles[i + 1]],
				mesh.uv[mesh.triangles[i + 2]]
			};
			mesh2.triangles = new int[24]
			{
				0, 2, 3, 2, 5, 3, 0, 3, 1, 1,
				3, 4, 1, 4, 2, 2, 4, 5, 2, 0,
				1, 5, 4, 3
			};
			mesh2.RecalculateNormals();
			(gameObject.GetComponent<Collider>() as MeshCollider).sharedMesh = mesh2;
			gameObject.transform.parent = meshFilter.transform;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			pieces[i / 3] = gameObject;
		}
		mesh.triangles = new int[0];
		mesh.vertices = new Vector3[0];
		mesh.uv = new Vector2[0];
		mesh.normals = new Vector3[0];
		base.transform.localScale = localScale;
		Object.Destroy(GetComponent<Collider>());
	}

	public GameObject[] GetPieces()
	{
		return pieces;
	}
}
