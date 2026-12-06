using SocialPoint.AssetSerializer.Helpers;
using UnityEngine;

public class JSONSceneContainer : MonoBehaviour
{
	public TextAsset serializationJSONData;

	public GameObject[] rootGameObjects;

	public int[] rootGameObjectIDs;

	public Object[] serializedAssets;

	public int[] serializedAssetIDs;

	private void Awake()
	{
		BuildUnityObjectAnnotatorSingleton.ReadMapperFromSceneContainer(serializedAssets, serializedAssetIDs);
		ComponentHelper.DeserializeScene(this);
		Object.Destroy(base.gameObject);
	}
}
