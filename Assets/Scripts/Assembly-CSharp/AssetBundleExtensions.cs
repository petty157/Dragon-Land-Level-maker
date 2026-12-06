using System;
using UnityEngine;

public static class AssetBundleExtensions
{
	public static SPAssetBundleRequest LoadAsyncAndLinkBehaviours(this AssetBundle bundle, string name, Type type)
	{
		SPAssetBundleRequest sPAssetBundleRequest = new SPAssetBundleRequest();
		sPAssetBundleRequest.bundle = bundle;
		sPAssetBundleRequest.name = name;
		sPAssetBundleRequest.type = type;
		return sPAssetBundleRequest;
	}
}
