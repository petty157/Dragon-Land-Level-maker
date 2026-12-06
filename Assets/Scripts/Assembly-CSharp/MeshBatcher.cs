using System;
using System.Collections;
using System.Collections.Generic;
using SocialPoint.Utils;
using UnityEngine;

public class MeshBatcher : MonoBehaviour
{
	private class MeshStrip
	{
		public List<int> strip = new List<int>();
	}

	public enum Status
	{
		None = 0,
		Running = 1,
		Batched = 2
	}

	public delegate void BatchStatusChangedDelegate(Status status);

	public bool BatchOnStart = true;

	public bool DebugColors;

	public bool DebugLogWarnings = true;

	public bool BatchAutoUpdate;

	public bool DestroyOriginalMesh = true;

	public UnityLayer Layer;

	private Status _status;

	[Range(0f, 65000f)]
	public int maxVertexsPerCombinedMesh = 65000;

	private IEnumerator _coroutine;

	private Dictionary<GameObject, IList<GameObject>> batchedReferences = new Dictionary<GameObject, IList<GameObject>>();

	private int skippedFramesBeforeBatching = 5;

	public Status BatchStatus
	{
		get
		{
			return _status;
		}
		set
		{
			if (value != _status)
			{
				_status = value;
				OnBatchStatusChanged(value);
			}
		}
	}

	public event BatchStatusChangedDelegate BatchStatusChangedEvent;

	private void LogWarning(object message, UnityEngine.Object context = null)
	{
	}

	private void OnBatchStatusChanged(Status status)
	{
		if (status != Status.Running)
		{
			GC.Collect();
		}
		if (this.BatchStatusChangedEvent != null)
		{
			this.BatchStatusChangedEvent(status);
		}
	}

	private IEnumerator BatchCoroutine()
	{
		for (int i = 0; i < skippedFramesBeforeBatching; i++)
		{
			yield return null;
		}
		int[] lightmapIndices = GetLightmapIndices();
		int[] array = lightmapIndices;
		foreach (int lightmapIndex in array)
		{
			if (lightmapIndex < -1 || lightmapIndex > 255)
			{
				continue;
			}
			MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>();
			meshFilters = RemoveDisabledRenderersAndNoneLightmap(meshFilters, lightmapIndex);
			if (meshFilters.Length == 0)
			{
				continue;
			}
			List<MeshFilter> meshFiltersList = new List<MeshFilter>();
			meshFiltersList.AddRange(meshFilters);
			List<List<MeshFilter>> meshFiltersListRanges = new List<List<MeshFilter>>();
			int accumVerts = 0;
			int totalAccumVerts = 0;
			int lastIdx = 0;
			for (int k = 0; k < meshFilters.Length; k++)
			{
				bool lastMeshFilter = k + 1 == meshFilters.Length;
				MeshFilter mf = meshFilters[k];
				accumVerts += mf.sharedMesh.vertexCount;
				totalAccumVerts += mf.sharedMesh.vertexCount;
				if (accumVerts > maxVertexsPerCombinedMesh || lastMeshFilter)
				{
					int count = ((!lastMeshFilter) ? (k - lastIdx) : (k + 1 - lastIdx));
					List<MeshFilter> mfl = meshFiltersList.GetRange(lastIdx, count);
					meshFiltersListRanges.Add(mfl);
					lastIdx = k;
					accumVerts = 0;
				}
			}
			foreach (List<MeshFilter> mfl2 in meshFiltersListRanges)
			{
				List<MeshRenderer> meshRenderersList = new List<MeshRenderer>();
				foreach (MeshFilter mf2 in mfl2)
				{
					MeshRenderer mr = mf2.GetComponent<MeshRenderer>();
					meshRenderersList.Add(mr);
				}
				MeshRenderer[] meshRenderers = meshRenderersList.ToArray();
				List<Material> materials = UniqueMaterialsForRenderers(meshRenderers);
				List<MeshStrip> strips = new List<MeshStrip>();
				for (int l = 0; l < materials.Count; l++)
				{
					strips.Add(new MeshStrip());
				}
				BatchLightmapIndexRange(lightmapIndex, mfl2.ToArray(), materials, strips);
				yield return null;
			}
			foreach (List<MeshFilter> mfl3 in meshFiltersListRanges)
			{
				mfl3.Clear();
			}
			meshFiltersListRanges.Clear();
		}
		if (batchedReferences.Count > 0)
		{
			BatchStatus = Status.Batched;
		}
		else
		{
			BatchStatus = Status.None;
		}
		yield return null;
	}

	private void BatchLightmapIndexRange(int lightmapIndex, MeshFilter[] meshFilters, List<Material> materials, List<MeshStrip> strips)
	{
		if (meshFilters.Length == 0)
		{
			return;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector3> list2 = new List<Vector3>();
		List<Vector2> list3 = new List<Vector2>();
		List<Vector2> list4 = new List<Vector2>();
		List<Color> list5 = new List<Color>();
		List<GameObject> list6 = new List<GameObject>();
		foreach (MeshStrip strip in strips)
		{
			strip.strip.Clear();
		}
		foreach (MeshFilter meshFilter in meshFilters)
		{
			int count = list.Count;
			Vector3[] vertices = meshFilter.sharedMesh.vertices;
			Vector3[] array = new Vector3[vertices.Length];
			for (int j = 0; j < vertices.Length; j++)
			{
				array[j] = base.transform.InverseTransformPoint(meshFilter.transform.TransformPoint(vertices[j]));
			}
			list.AddRange(array);
			list2.AddRange(meshFilter.sharedMesh.normals);
			list3.AddRange(meshFilter.sharedMesh.uv);
			if (lightmapIndex >= 0 && lightmapIndex < 255)
			{
				Vector2[] uv = meshFilter.sharedMesh.uv2;
				Vector4 lightmapScaleOffset = meshFilter.GetComponent<Renderer>().lightmapScaleOffset;
				Vector2 vector = new Vector2(lightmapScaleOffset.x, lightmapScaleOffset.y);
				Vector2 vector2 = new Vector2(lightmapScaleOffset.z, lightmapScaleOffset.w);
				for (int k = 0; k < uv.Length; k++)
				{
					uv[k] = vector2 + new Vector2(vector.x * uv[k].x, vector.y * uv[k].y);
				}
				list4.AddRange(uv);
			}
			if (meshFilter.sharedMesh.colors.Length == 0)
			{
				Color[] array2 = new Color[meshFilter.sharedMesh.vertexCount];
				for (int l = 0; l < meshFilter.sharedMesh.vertexCount; l++)
				{
					array2[l] = Color.white;
				}
				list5.AddRange(array2);
			}
			else
			{
				list5.AddRange(meshFilter.sharedMesh.colors);
			}
			list6.Add(meshFilter.gameObject);
			for (int m = 0; m < meshFilter.sharedMesh.subMeshCount && m < meshFilter.GetComponent<Renderer>().sharedMaterials.Length; m++)
			{
				int[] array3 = meshFilter.sharedMesh.GetTriangles(m);
				if (MeshIsFlipped(meshFilter))
				{
					array3 = ReverseTriangleWinding(array3);
				}
				for (int n = 0; n < array3.Length; n++)
				{
					array3[n] += count;
				}
				int index = materials.IndexOf(meshFilter.GetComponent<Renderer>().sharedMaterials[m]);
				strips[index].strip.AddRange(array3);
			}
		}
		MakeMeshChild("MeshLightmapIndex_" + lightmapIndex + "_" + list.Count, list.ToArray(), list2.ToArray(), list3.ToArray(), list4.ToArray(), list5.ToArray(), list6, strips.ToArray(), materials.ToArray(), lightmapIndex);
		foreach (MeshFilter meshFilter2 in meshFilters)
		{
			if (DestroyOriginalMesh)
			{
				UnityEngine.Object.DestroyImmediate(meshFilter2.GetComponent<Renderer>());
				UnityEngine.Object.DestroyImmediate(meshFilter2);
			}
			else
			{
				meshFilter2.GetComponent<Renderer>().enabled = false;
			}
		}
		list.Clear();
		list2.Clear();
		list3.Clear();
		list4.Clear();
		list5.Clear();
		foreach (MeshStrip strip2 in strips)
		{
			strip2.strip.Clear();
		}
	}

	private void MakeMeshChild(string name, Vector3[] verts, Vector3[] norms, Vector2[] uv0s, Vector2[] uv1s, Color[] cols, IList<GameObject> gos, MeshStrip[] subMeshes, Material[] materials, int lightmapIndex)
	{
		Mesh mesh = new Mesh();
		mesh.name = name;
		if (norms.Length < verts.Length && ServiceLocator.IsValid && ServiceLocator.Instance.Breadcrumbs != null)
		{
			ServiceLocator.Instance.Breadcrumbs.Log(string.Format("Number of Normals smaller then the number of Vertices : {0} - {1}", norms.Length, verts.Length));
		}
		mesh.vertices = verts;
		if (norms != null && norms.Length == verts.Length)
		{
			mesh.normals = norms;
		}
		mesh.uv = uv0s;
		if (uv1s != null && uv1s.Length == verts.Length)
		{
			mesh.uv2 = uv1s;
		}
		if (cols != null && cols.Length == verts.Length)
		{
			mesh.colors = cols;
		}
		mesh.subMeshCount = materials.Length;
		for (int i = 0; i < subMeshes.Length; i++)
		{
			mesh.SetTriangles(subMeshes[i].strip.ToArray(), i);
		}
		GameObject gameObject = new GameObject(name);
		Transform transform = gameObject.transform;
		transform.parent = base.transform;
		transform.localPosition = Vector3.zero;
		transform.localScale = Vector3.one;
		transform.localRotation = Quaternion.identity;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		meshFilter.sharedMesh = mesh;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterials = materials;
		meshRenderer.lightmapIndex = lightmapIndex;
		if (DebugColors)
		{
			meshRenderer.material.color = new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value);
		}
		gameObject.layer = Layer.LayerIndex;
		batchedReferences.Add(gameObject, gos);
	}

	private int[] ReverseTriangleWinding(int[] triangleStrip)
	{
		int[] array = new int[triangleStrip.Length];
		for (int i = 0; i < triangleStrip.Length; i += 3)
		{
			array[i] = triangleStrip[i];
			array[i + 1] = triangleStrip[i + 2];
			array[i + 2] = triangleStrip[i + 1];
		}
		return array;
	}

	private bool MeshIsFlipped(MeshFilter m)
	{
		Vector3 lossyScale = m.transform.lossyScale;
		return lossyScale.x * lossyScale.y * lossyScale.z < 0f;
	}

	private MeshFilter[] RemoveDisabledRenderersAndNoneLightmap(MeshFilter[] mfs, int removeMeshesWithLightmapIndexesThatDontMatchThisValue)
	{
		List<MeshFilter> list = new List<MeshFilter>();
		list.AddRange(mfs);
		List<MeshFilter> list2 = new List<MeshFilter>();
		list2.AddRange(mfs);
		for (int i = 0; i < mfs.Length; i++)
		{
			MeshFilter meshFilter = list2[i];
			if (!isMeshBatchReady(meshFilter) || !meshFilter.GetComponent<Renderer>().enabled || meshFilter.GetComponent<Renderer>().lightmapIndex != removeMeshesWithLightmapIndexesThatDontMatchThisValue || meshFilter.sharedMesh.vertexCount > maxVertexsPerCombinedMesh || isAlreadyBatched(meshFilter.gameObject))
			{
				list.Remove(list2[i]);
			}
		}
		return list.ToArray();
	}

	private List<Material> UniqueMaterialsForRenderers(MeshRenderer[] meshRenderers)
	{
		HashSet<Material> hashSet = new HashSet<Material>();
		foreach (MeshRenderer meshRenderer in meshRenderers)
		{
			Material[] sharedMaterials = meshRenderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if ((bool)material && !hashSet.Contains(material))
				{
					hashSet.Add(material);
				}
			}
		}
		return new List<Material>(hashSet);
	}

	private int[] GetLightmapIndices()
	{
		MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
		HashSet<int> hashSet = new HashSet<int>();
		MeshRenderer[] array = componentsInChildren;
		foreach (MeshRenderer meshRenderer in array)
		{
			if (!hashSet.Contains(meshRenderer.lightmapIndex))
			{
				hashSet.Add(meshRenderer.lightmapIndex);
			}
		}
		int[] array2 = new int[hashSet.Count];
		hashSet.CopyTo(array2);
		return array2;
	}

	private void Start()
	{
		OnBatchStatusChanged(Status.None);
		if (BatchOnStart)
		{
			Batch();
		}
		StartCoroutine(LaunchBatch());
	}

	private IEnumerator LaunchBatch()
	{
		while (true)
		{
			if (BatchAutoUpdate)
			{
				Batch();
				yield return StartCoroutine(CoroutineUtils.WaitForRealSeconds(1f));
			}
			yield return null;
		}
	}

	public void Batch()
	{
		if (_status != Status.Running)
		{
			BatchStatus = Status.Running;
			_coroutine = BatchCoroutine();
			StartCoroutine(_coroutine);
		}
	}

	public void Unbatch()
	{
		if (_status == Status.Running || DestroyOriginalMesh)
		{
			return;
		}
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = null;
		}
		foreach (KeyValuePair<GameObject, IList<GameObject>> batchedReference in batchedReferences)
		{
			UnbatchByKey(batchedReference.Key);
		}
		batchedReferences.Clear();
		BatchStatus = Status.None;
	}

	private void UnbatchByKey(GameObject batchedObject)
	{
		IList<GameObject> value;
		if (!batchedReferences.TryGetValue(batchedObject, out value))
		{
			return;
		}
		foreach (GameObject item in value)
		{
			MeshFilter component = item.GetComponent<MeshFilter>();
			component.GetComponent<Renderer>().enabled = true;
		}
		value.Clear();
		MeshFilter component2 = batchedObject.GetComponent<MeshFilter>();
		UnityEngine.Object.DestroyImmediate(component2.sharedMesh);
		UnityEngine.Object.DestroyImmediate(component2.GetComponent<Renderer>().material);
		UnityEngine.Object.DestroyImmediate(batchedObject);
	}

	private GameObject GetBatchedObject(GameObject originalObject)
	{
		foreach (KeyValuePair<GameObject, IList<GameObject>> batchedReference in batchedReferences)
		{
			IList<GameObject> value = batchedReference.Value;
			foreach (GameObject item in value)
			{
				if (originalObject == item)
				{
					return batchedReference.Key;
				}
			}
		}
		return null;
	}

	public void UnbatchObject(GameObject originalObject)
	{
		if (_status != Status.Running && !DestroyOriginalMesh)
		{
			GameObject batchedObject = GetBatchedObject(originalObject);
			if (!(batchedObject == null))
			{
				UnbatchByKey(batchedObject);
				batchedReferences.Remove(batchedObject);
			}
		}
	}

	private bool isMeshBatchReady(MeshFilter mf)
	{
		if (!mf)
		{
			LogWarning("Doesn't exist meshFilter");
			return false;
		}
		if (!mf.sharedMesh)
		{
			LogWarning("Doesn't exist SharedMesh in gameObject with name " + mf.gameObject.name, mf.gameObject);
			return false;
		}
		if (!mf.GetComponent<Renderer>())
		{
			LogWarning("Doesn't exist Renderer component in gameObject with name " + mf.gameObject.name, mf.gameObject);
			return false;
		}
		if (mf.GetComponent<Renderer>().isPartOfStaticBatch)
		{
			LogWarning("Disable Static Batching for object: " + mf.gameObject.name, mf.gameObject);
			return false;
		}
		if (mf.sharedMesh.uv2.Length == 0 && mf.GetComponent<Renderer>().lightmapIndex >= 0 && mf.GetComponent<Renderer>().lightmapIndex < 255)
		{
			LogWarning("Mesh '" + mf.name + "' - uv1 size: " + mf.sharedMesh.uv2.Length + " needs LightMap UV to be generated.", mf.gameObject);
			return false;
		}
		if (mf.gameObject.layer > 0)
		{
			LogWarning("Can not batch object with non default layer. Object: '" + mf.gameObject.name + "' - Layer: " + mf.gameObject.layer + ".", mf.gameObject);
			return false;
		}
		return true;
	}

	private bool isAlreadyBatched(GameObject go)
	{
		return batchedReferences.ContainsKey(go);
	}
}
