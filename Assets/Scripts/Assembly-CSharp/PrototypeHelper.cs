using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrototypeHelper
{
	private const string PerformanceInfoGameObjectName = "UpdatePerformanceInfo";

	private static float kRadianToAngle = 180f / (float)Math.PI;

	public static void RotateYToDir(this Transform transform, Vector3 dir, float stepSize)
	{
		float yAngleToDir = transform.GetYAngleToDir(dir.normalized);
		transform.RotateY(yAngleToDir * stepSize);
	}

	public static void RotateYToPoint(this Transform transform, Vector3 point, float stepSize)
	{
		float yAngleToDir = transform.GetYAngleToDir((point - transform.position).normalized);
		transform.RotateY(yAngleToDir * stepSize);
	}

	public static Material GetMaterial(this Transform parent)
	{
		if (parent == null)
		{
			return null;
		}
		if ((bool)parent.GetComponent<SkinnedMeshRenderer>())
		{
			SkinnedMeshRenderer component = parent.GetComponent<SkinnedMeshRenderer>();
			if ((bool)component && component.sharedMaterial != null && (component.sharedMaterial.shader.name.Contains("Unlit") || component.sharedMaterial.shader.name.Contains("MatCap") || component.sharedMaterial.shader.name.Contains("SOLID")))
			{
				return component.sharedMaterial;
			}
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			Material material = parent.GetChild(i).GetMaterial();
			if (material != null)
			{
				return material;
			}
		}
		return null;
	}

	public static void changeMaterial(this Transform parent, Material mat)
	{
		SkinnedMeshRenderer component = parent.GetComponent<SkinnedMeshRenderer>();
		if ((bool)component && (bool)component.sharedMaterial && (component.sharedMaterial.shader.name.Contains("Unlit") || component.sharedMaterial.shader.name.Contains("MatCap") || component.sharedMaterial.shader.name.Contains("SOLID")))
		{
			component.sharedMaterial = mat;
		}
		MeshRenderer component2 = parent.GetComponent<MeshRenderer>();
		if ((bool)component2 && (bool)component2.sharedMaterial && component2.sharedMaterial.shader.name.Contains("Unlit"))
		{
			component2.sharedMaterial = mat;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).changeMaterial(mat);
		}
	}

	public static void UpdateCollidersVisibility(bool enabled, bool forceDisable)
	{
		UIButton[] array = UnityEngine.Object.FindObjectsOfType<UIButton>();
		for (int i = 0; i < array.Length; i++)
		{
			GateNode component = array[i].GetComponent<GateNode>();
			if (component != null)
			{
				BoxCollider component2 = array[i].GetComponent<BoxCollider>();
				if (component2 != null)
				{
					component2.enabled = enabled;
				}
			}
			else if (array[i].tag != "NoDisable" || forceDisable || enabled)
			{
				array[i].isEnabled = enabled;
				array[i].state = ((!enabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
			}
		}
		UIScrollView[] array2 = UnityEngine.Object.FindObjectsOfType<UIScrollView>();
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j].enabled = enabled;
		}
	}

	public static Rect GetNewForcedCameraRect(bool forceResolution, Camera screenShotCamera, float baseResolutionWidth = 1280f, float baseResolutionHeight = 640f)
	{
		float x = screenShotCamera.rect.x;
		float y = screenShotCamera.rect.y;
		float width = screenShotCamera.rect.width;
		float height = screenShotCamera.rect.height;
		if (forceResolution)
		{
			float num = baseResolutionWidth / baseResolutionHeight;
			float num2 = (float)Screen.width / (float)Screen.height;
			float num3 = num2 / num;
			if (num3 < 1f)
			{
				x = 0f;
				y = (1f - num3) * 0.5f;
				width = 1f;
				height = num3;
			}
			else
			{
				float num4 = 1f / num3;
				x = (1f - num4) * 0.5f;
				y = 0f;
				width = num4;
				height = 1f;
			}
		}
		return new Rect(x, y, width, height);
	}

	public static void GetScreenShotTextureAndSave(Camera screenShotCamera, string filetoSaveName, bool forceResolution = false, bool forceUpdownSample = false)
	{
		Texture2D screenShotTexture = GetScreenShotTexture(screenShotCamera, forceResolution, forceUpdownSample);
		byte[] bytes = screenShotTexture.EncodeToPNG();
		string path = Path.Combine(Application.persistentDataPath, filetoSaveName);
		File.WriteAllBytes(path, bytes);
		Resources.UnloadAsset(screenShotTexture);
		screenShotTexture.Destroy();
		screenShotTexture = null;
	}

	public static Texture2D GetScreenShotTexture(Camera screenShotCamera, bool forceResolution = false, bool forceUpdownSample = false, bool restoreCameraRect = true)
	{
		float num = 1f;
		if (forceUpdownSample)
		{
			num = RenderData.GetSettingUpdownSampleFactor();
		}
		Rect rect = new Rect(screenShotCamera.rect);
		RenderTexture active = RenderTexture.active;
		screenShotCamera.rect = GetNewForcedCameraRect(forceResolution, screenShotCamera);
		int num2 = (int)((float)Screen.width * num * screenShotCamera.rect.width);
		int num3 = (int)((float)Screen.height * num * screenShotCamera.rect.height);
		Rect source = new Rect((float)Screen.width * num * screenShotCamera.rect.x, (float)Screen.height * num * screenShotCamera.rect.y, num2, num3);
		RenderTexture renderTexture = (screenShotCamera.targetTexture = new RenderTexture((int)((float)Screen.width * num), (int)((float)Screen.height * num), 16));
		screenShotCamera.Render();
		RenderTexture.active = renderTexture;
		Texture2D texture2D = new Texture2D(num2, num3, TextureFormat.RGB24, false);
		texture2D.ReadPixels(source, 0, 0);
		texture2D.Apply();
		if (restoreCameraRect)
		{
			screenShotCamera.rect = rect;
		}
		screenShotCamera.targetTexture = null;
		RenderTexture.active = active;
		renderTexture.Destroy();
		renderTexture = null;
		return texture2D;
	}

	public static string SaveFileToDisk(Texture2D texture, string imagenName)
	{
		byte[] bytes = texture.EncodeToPNG();
		string text = Path.Combine(Application.persistentDataPath, imagenName);
		File.WriteAllBytes(text, bytes);
		return text;
	}

	public static bool CanSendFunnelBossLevel()
	{
		return GameData.Instance.GameMode == GAMEMODE.EPISODE && UserState.Instance.EpisodeMaxLevelReached == (int)GameData.Instance.GetGlobalSettingsByKey("level_funnel_boss", 4f);
	}

	public static void UpdateCollidersVisibility(bool enabled, GameObject parent, bool forceDisable)
	{
		UIButton[] componentsInChildren = parent.GetComponentsInChildren<UIButton>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].tag != "NoDisable" || forceDisable || enabled)
			{
				componentsInChildren[i].isEnabled = enabled;
				componentsInChildren[i].state = ((!enabled) ? UIButtonColor.State.Disabled : UIButtonColor.State.Normal);
			}
		}
		UIScrollView[] componentsInChildren2 = parent.GetComponentsInChildren<UIScrollView>();
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].enabled = enabled;
		}
	}

	public static UIRoot GetUIRoot(Transform child)
	{
		return GetComponentInParentRecursive<UIRoot>(child);
	}

	public static void UpdateCollidersChild(Transform parent, bool enabled)
	{
		if ((bool)parent.GetComponent<BoxCollider>())
		{
			parent.GetComponent<BoxCollider>().enabled = enabled;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			UpdateCollidersChild(parent.GetChild(i), enabled);
		}
	}

	public static void getMaterialName(this Transform parent, ref string name)
	{
		SkinnedMeshRenderer component = parent.GetComponent<SkinnedMeshRenderer>();
		if ((bool)component && component.sharedMaterial.shader.name.Contains("Unlit"))
		{
			name = component.sharedMaterial.name;
			return;
		}
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).getMaterialName(ref name);
		}
	}

	public static void RotateY(this Transform transform, float deltaAngle)
	{
		Quaternion quaternion = Quaternion.AngleAxis(deltaAngle, new Vector3(0f, 1f, 0f));
		Quaternion rotation = transform.rotation * quaternion;
		transform.rotation = rotation;
	}

	public static float GetYAngleToPoint(this Transform transform, Vector3 point)
	{
		return transform.GetYAngleToDir((point - transform.position).normalized);
	}

	public static float GetYAngleToDir(this Transform transform, Vector3 dir)
	{
		dir.Normalize();
		float x = Vector3.Dot(dir, transform.forward.normalized);
		float y = Vector3.Dot(dir, transform.right.normalized);
		float num = Mathf.Atan2(y, x);
		return kRadianToAngle * num;
	}

	public static Transform GetChildRecursive(this Transform trans, string name, bool permitContains = false)
	{
		Component[] componentsInChildren = trans.GetComponentsInChildren(typeof(Transform), true);
		Component[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = (Transform)array[i];
			if (transform.name == name)
			{
				return transform;
			}
			if (permitContains && transform.name.Contains(name))
			{
				return transform;
			}
		}
		return null;
	}

	public static Vector3 HorizontalComponents(Vector3 vector)
	{
		Vector3 zero = Vector3.zero;
		zero.x = vector.x;
		zero.z = vector.z;
		return zero;
	}

	public static float HorizontalDistance(Vector3 a, Vector3 b)
	{
		a = HorizontalComponents(a);
		b = HorizontalComponents(b);
		return Vector3.Distance(a, b);
	}

	public static Vector3 VerticalComponent(Vector3 vector)
	{
		Vector3 zero = Vector3.zero;
		zero.y = vector.y;
		return zero;
	}

	public static string FormatValueWithPoints(float value)
	{
		return value.ToString("##,0.#", ServiceLocator.Instance.LocalizationManager.CurrentCultureInfo);
	}

	public static string FormatMonthDayCulture(DateTime dateTime)
	{
		return dateTime.ToString("d", ServiceLocator.Instance.LocalizationManager.CurrentCultureInfo);
	}

	public static string FormatValueWithPoints(int value)
	{
		return FormatValueWithPoints((float)value);
	}

	public static string FormatTimeMinSec(float time)
	{
		int num = (int)time % 60;
		int num2 = (int)(time / 60f);
		string text = string.Empty;
		if (num < 10)
		{
			text = "0";
		}
		text += num;
		string text2 = string.Empty;
		if (num2 < 10)
		{
			text2 = "0";
		}
		text2 += num2;
		return text2 + ":" + text;
	}

	public static string FormatTournamentTime(float time)
	{
		if (time > 86400f)
		{
			int num = (int)(time / 86400f);
			int num2 = (int)(time / 3600f) % 24;
			int num3 = (int)(time / 60f) % 60;
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format1");
			return string.Format(word, num.ToString("#0"), num2.ToString("#0"), num3.ToString("#0"));
		}
		int num4 = (int)(time / 3600f);
		int num5 = (int)(time / 60f) % 60;
		int num6 = (int)time % 60;
		string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format2");
		return string.Format(word2, num4.ToString("#0"), num5.ToString("#0"), num6.ToString("#0"));
	}

	public static string FormatTournamentGlobalResetTime(float time)
	{
		if (time > 86400f)
		{
			int num = (int)(time / 86400f);
			int num2 = (int)(time / 3600f) % 24;
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format3");
			return string.Format(word, num.ToString("#0"), num2.ToString("#0"));
		}
		if (time > 3600f)
		{
			int num3 = (int)(time / 3600f);
			int num4 = (int)(time / 60f) % 60;
			string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format4");
			return string.Format(word2, num3.ToString("#0"), num4.ToString("#0"));
		}
		int num5 = (int)(time / 60f);
		int num6 = (int)time % 60;
		string word3 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format5");
		return string.Format(word3, num5.ToString("#0"), num6.ToString("#0"));
	}

	public static string FormatTimeHourMinSec(float time)
	{
		int num = (int)time % 60;
		int num2 = (int)(time / 60f) % 60;
		int num3 = (int)(time / 3600f);
		return num3.ToString("00") + ":" + num2.ToString("00") + ":" + num.ToString("00");
	}

	public static string FormatTimeMinSecMil(float time)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(time);
		return string.Format("{0:00} : {1:00} : {2:00}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
	}

	public static string FormatTimeBiggerDigits(float time)
	{
		int num = (int)(time / 86400f);
		int num2 = (int)(time / 3600f) % 24;
		int num3 = (int)(time / 60f) % 60;
		int num4 = (int)time % 60;
		if (num > 0 && num2 > 0)
		{
			string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format9");
			return string.Format(word, num.ToString(), num2.ToString());
		}
		if (num2 > 0 && num3 > 0)
		{
			string word2 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format10");
			return string.Format(word2, num2.ToString(), num3.ToString());
		}
		if (num3 > 0)
		{
			string word3 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format8");
			return string.Format(word3, num3.ToString(), num4.ToString());
		}
		string word4 = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format11");
		return string.Format(word4, num4.ToString());
	}

	public static string FormatTimeMinSecWithLetters(float time)
	{
		int num = (int)time % 60;
		int num2 = (int)(time / 60f);
		string text = string.Empty;
		if (num < 10)
		{
			text = "0";
		}
		text += num;
		string text2 = string.Empty;
		if (num2 < 10)
		{
			text2 = "0";
		}
		text2 += num2;
		string word = ServiceLocator.Instance.LocalizationManager.GetWord("tid_time_format8");
		return string.Format(word, text2, text);
	}

	public static void GetInstanceIfNull<T>(ref T obj) where T : UnityEngine.Object
	{
		if (obj == null)
		{
			obj = UnityEngine.Object.FindObjectOfType<T>();
		}
	}

	public static T GetComponentInParentRecursive<T>(Transform t) where T : Component
	{
		T component = t.GetComponent<T>();
		if ((bool)component)
		{
			return component;
		}
		if (t.parent == null)
		{
			return (T)null;
		}
		return GetComponentInParentRecursive<T>(t.parent);
	}

	public static T GetComponentInChildrenRecursive<T>(Transform t) where T : Component
	{
		T component = t.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			component = GetComponentInChildrenRecursive<T>(t.GetChild(i));
			if (component != null)
			{
				return component;
			}
		}
		return (T)null;
	}

	public static void GetInstanceIfNullByTag<T>(ref T obj, string tag) where T : Component
	{
		if (!(obj == null))
		{
			return;
		}
		GameObject gameObject = GameObject.FindGameObjectWithTag(tag);
		if ((bool)gameObject)
		{
			T component = gameObject.GetComponent<T>();
			if ((bool)component)
			{
				obj = component;
			}
		}
	}

	public static void ChangeLayerAndChildrens(this Transform parent, int layer)
	{
		parent.gameObject.layer = layer;
		for (int i = 0; i < parent.childCount; i++)
		{
			parent.GetChild(i).ChangeLayerAndChildrens(layer);
		}
	}

	public static bool IsEnemy(GameObject enemy)
	{
		return enemy.GetComponent<IEnemy>() != null && !enemy.GetComponent<IEnemy>().IsDead() && enemy.GetComponent<IEnemy>().GetEnemyType() != EnemyType.KICKING_BOMB;
	}

	public static GameObject ChooseEnemy(List<GameObject> enemies, Transform player, float kMaxAngle, float kMaxHeight, float kMaxDistanceVisiblity)
	{
		GameObject result = null;
		Vector3 forward = player.forward;
		forward.y = 0f;
		bool flag = true;
		float num = 1000f;
		foreach (GameObject enemy in enemies)
		{
			Vector3 vector = enemy.transform.position - player.position;
			float num2 = Mathf.Abs(enemy.transform.position.y - player.position.y);
			float num3 = Vector3.SqrMagnitude(Vector3.zero - vector);
			float num4 = Vector3.Angle(player.forward, vector.normalized);
			if (num4 < kMaxAngle && num2 < kMaxHeight && num3 < kMaxDistanceVisiblity * kMaxDistanceVisiblity && (enemy.tag == "Boxes" || IsEnemy(enemy)))
			{
				if (flag)
				{
					result = enemy;
					num = num3;
					flag = false;
				}
				else if (num3 < num)
				{
					result = enemy;
					num = num3;
				}
			}
		}
		return result;
	}

	public static void RotationProjectile(GameObject targetEnemy, Transform projectile, float kMinAngleToStartRotate, float kAngleRotate)
	{
		if ((bool)targetEnemy)
		{
			Vector3 normalized = (targetEnemy.transform.position - projectile.position).normalized;
			int num = ((!(Vector3.Cross(projectile.forward, normalized).y < 0f)) ? 1 : (-1));
			float num2 = Vector2.Angle(new Vector2(projectile.forward.x, projectile.forward.z), new Vector2(normalized.x, normalized.z));
			if (num2 > kMinAngleToStartRotate)
			{
				projectile.Rotate(Vector3.up * num * kAngleRotate * Time.fixedDeltaTime);
			}
		}
	}

	public static Vector3 GetWorldCoordinatesInDifferentsCameras(Camera camSource, Camera camDest, Vector3 worldPosition)
	{
		Vector3 position = camSource.WorldToScreenPoint(worldPosition);
		return camDest.GetComponent<Camera>().ScreenToWorldPoint(position);
	}

	public static Vector3 GetVectorForceStandard(Vector3 movement, Vector3 desired, float elasticity)
	{
		Vector3 zero = Vector3.zero;
		return Vector3.Lerp(movement, desired, elasticity * GetDeltaTimeToLerp());
	}

	public static void DrawGizmos(Transform parent)
	{
		for (int i = 1; i < parent.childCount; i++)
		{
			Transform child = parent.GetChild(i - 1);
			Transform child2 = parent.GetChild(i);
			Gizmos.DrawLine(child.position, child2.position);
		}
	}

	public static float GetDeltaTimeToLerp()
	{
		return Time.deltaTime / (Mathf.Ceil(1.6666667f) / 100f);
	}

	public static float GetDesiredYRotation(Vector2 movementVector, Vector3 eulerAngles)
	{
		Vector3 vector = eulerAngles;
		if (movementVector != Vector2.zero)
		{
			float num = Mathf.Atan2(movementVector.x, movementVector.y) * 57.29578f;
			if (vector.y - num > 180f)
			{
				num += 360f;
			}
			if (num - vector.y > 180f)
			{
				vector.y += 360f;
			}
			return num;
		}
		return vector.y;
	}

	public static void MovementProjectile(Transform projectile, Vector3 position)
	{
		projectile.GetComponent<Rigidbody>().MovePosition(position);
	}

	public static void setPositionInGround(this Transform transform)
	{
		RaycastHit hitInfo;
		if (Physics.Raycast(transform.position + Vector3.up * 3f, Vector3.down, out hitInfo, 5f))
		{
			Vector3 position = transform.position;
			position.y = hitInfo.point.y + 0.01f;
			transform.position = position;
		}
	}

	public static int GetLifes(ProxyPlayer player)
	{
		int result = 0;
		if (player != null && player.GetDragon() != null && player.GetDragon().GetComponent<LifePlayer>() != null)
		{
			result = player.GetDragon().GetComponent<LifePlayer>().GetHP();
		}
		return result;
	}

	public static bool IsRaceType()
	{
		bool flag = (bool)GameController.instance && GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.RACE;
		bool flag2 = (bool)GameController.instance && GameController.instance.GameMode.GetGameMode() == IGameMode.GameModeType.MULTIPLAYER_LIKE_RACE;
		return flag || flag2;
	}

	public static Animator getComponentAnimator(Transform t)
	{
		return GetComponentInChildrenRecursive<Animator>(t);
	}

	public static void PlaceElementOnFloor(GameObject go)
	{
		RaycastHit hitInfo;
		if (!(go == null) && Physics.Raycast(go.transform.position + Vector3.up * 0.05f, -Vector3.up, out hitInfo, 2f) && !hitInfo.collider.isTrigger)
		{
			go.transform.position = hitInfo.point + Vector3.up * 0.05f;
		}
	}

	public static float CubicEaseOut(float t, float b, float c, float d)
	{
		return c * ((t = t / d - 1f) * t * t + 1f) + b;
	}

	public static T Instantiate<T>(this T datGameObject, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
	{
		return UnityEngine.Object.Instantiate(datGameObject, position, rotation) as T;
	}

	public static T InstantiateWithName<T>(this T datGameObject, string name) where T : UnityEngine.Object
	{
		T result = datGameObject.Instantiate();
		result.name = name;
		return result;
	}

	public static T InstantiateWithName<T>(this T datGameObject, string name, Vector3 position, Quaternion rotation) where T : UnityEngine.Object
	{
		T result = datGameObject.Instantiate(position, rotation);
		result.name = name;
		return result;
	}

	public static T Instantiate<T>(this T datGameObject) where T : UnityEngine.Object
	{
		return (T)UnityEngine.Object.Instantiate(datGameObject);
	}

	public static void Destroy(this UnityEngine.Object datGameObject)
	{
		datGameObject.DestroyAfterThisSeconds(0f);
	}

	public static void DestroyAfterThisSeconds(this UnityEngine.Object datGameObject, float delaySeconds)
	{
		if (!(datGameObject == null))
		{
			UnityEngine.Object.Destroy(datGameObject, delaySeconds);
		}
	}

	public static T BreakIfNull<T>(this T datGameObject, string optionalMessage = null, params object[] formatArgs) where T : class
	{
		if (datGameObject == null)
		{
			Debug.LogError(string.Format("[ERROR] [{0}] object [{1}] is null{2}", Time.frameCount, typeof(T), (optionalMessage != null) ? (" --> " + string.Format(optionalMessage, formatArgs)) : string.Empty));
			Debug.Break();
		}
		return datGameObject;
	}

	public static T GetComponentBreakIfNull<T>(this GameObject datGameObject) where T : Component
	{
		return datGameObject.GetComponent<T>().BreakIfNull("This GameObject requires a component of type " + typeof(T).Name);
	}

	public static T InstantiateResource<T>(string prefabName) where T : Component
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(Resources.Load(prefabName)) as GameObject;
		return gameObject.GetComponent<T>();
	}

	public static void SetRecursiveActive(this GameObject obj, bool active)
	{
		obj.SetActive(active);
		for (int i = 0; i < obj.transform.childCount; i++)
		{
			Transform child = obj.transform.GetChild(i);
			child.gameObject.SetRecursiveActive(active);
		}
	}

	public static bool ConvertStringToVector3(string text, out Vector3 vector)
	{
		vector = Vector3.one * -1f;
		string[] array = text.Split(',');
		if (array.Length < 2)
		{
			return false;
		}
		if (array.Length == 2)
		{
			vector = new Vector3(array[0].ToFloat(0f), array[1].ToFloat(0f), 0f);
			return true;
		}
		if (array.Length == 3)
		{
			vector = new Vector3(array[0].ToFloat(0f), array[1].ToFloat(0f), array[2].ToFloat(0f));
			return true;
		}
		return false;
	}

	public static IEnumerator WaitAndDoAction(float seconds, Action action)
	{
		yield return new WaitForSeconds(seconds);
		action();
	}

	public static string GetSpriteNameGivenRequirement(float MaxHealth, float MaxAttack, DragonRequirements req, bool forceFirst = false)
	{
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return (!DoesDragonComplishRequirement(MaxHealth, MaxAttack, req) && !forceFirst) ? "cross" : "green";
		case DragonRequirements.Requirement.ATTACK_DMG:
			return (!DoesDragonComplishRequirement(MaxHealth, MaxAttack, req) && !forceFirst) ? "gr-attack_empty" : "gr-attack";
		default:
			return string.Empty;
		}
	}

	public static string GetSpriteNameGivenRequirement(DragonRequirements req, DragonUserState dus, bool forceFirst = false)
	{
		return GetSpriteNameGivenRequirement(dus.MaxHealth(), dus.AttackDamage(), req, forceFirst);
	}

	public static string GetDescriptionNameGivenRequirement(DragonRequirements req)
	{
		string result = string.Empty;
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			result = "tid_node_info_popup_life_x";
			break;
		case DragonRequirements.Requirement.JUMP_DMG:
			result = "tid_node_info_popup_jump_dmg_x";
			break;
		case DragonRequirements.Requirement.ATTACK_DMG:
			result = "tid_node_info_popup_attack_dmg_x";
			break;
		case DragonRequirements.Requirement.ARMOR:
			result = "tid_node_info_popup_armor_x";
			break;
		}
		return result;
	}

	public static string GetPopupDescriptionGivenRequirement(DragonRequirements req)
	{
		string result = string.Empty;
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			result = "tid_upgrade_your_dragon_desc_health";
			break;
		case DragonRequirements.Requirement.JUMP_DMG:
			result = "tid_upgrade_your_dragon_desc_jump_dmg";
			break;
		case DragonRequirements.Requirement.ATTACK_DMG:
			result = "tid_upgrade_your_dragon_desc_attack_dmg";
			break;
		case DragonRequirements.Requirement.ARMOR:
			result = "tid_upgrade_your_dragon_desc_armor";
			break;
		}
		return result;
	}

	public static string GetYourLabelGivenRequirement(DragonRequirements req)
	{
		string result = string.Empty;
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			result = "tid_your_health";
			break;
		case DragonRequirements.Requirement.JUMP_DMG:
			result = "tid_your_jump_dmg";
			break;
		case DragonRequirements.Requirement.ATTACK_DMG:
			result = "tid_your_attack_dmg";
			break;
		case DragonRequirements.Requirement.ARMOR:
			result = "tid_your_armor";
			break;
		}
		return result;
	}

	public static bool DoesDragonComplishRequirement(float MaxHealth, float MaxAttack, DragonRequirements req)
	{
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return MaxHealth >= req.Value;
		case DragonRequirements.Requirement.ATTACK_DMG:
			return MaxAttack >= req.Value;
		default:
			return false;
		}
	}

	public static bool DoesDragonComplishRequirement(DragonUserState dus, DragonRequirements req)
	{
		return dus != null && DoesDragonComplishRequirement(dus.MaxHealth(), dus.AttackDamage(), req);
	}

	public static float GetCurrentValueRequirement(DragonUserState dus, DragonRequirements req)
	{
		float num = 0f;
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return dus.MaxHealth();
		case DragonRequirements.Requirement.ATTACK_DMG:
			return dus.AttackDamage();
		default:
			return 0f;
		}
	}

	public static float GetCurrentValueRequirement(int dragonId, DragonRequirements req)
	{
		if (UserState.Instance.IsDragonOwned(dragonId))
		{
			DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(dragonId);
			return GetCurrentValueRequirement(dragonOwnedById, req);
		}
		DragonData dragonById = GameData.Instance.GetDragonById(dragonId);
		switch (req.StatRequirement)
		{
		case DragonRequirements.Requirement.LIFE:
			return dragonById.GetBaseLevelStat(STATS_DRAGON.HEALTH, dragonById.StartLevel);
		case DragonRequirements.Requirement.ATTACK_DMG:
			return dragonById.GetBaseLevelStat(STATS_DRAGON.ATTACK_DMG, dragonById.StartLevel);
		default:
			return 0f;
		}
	}

	public static int GetIndexOfChild(Transform parent, Transform child)
	{
		for (int i = 0; i < parent.childCount; i++)
		{
			if (parent.GetChild(i) == child)
			{
				return i;
			}
		}
		return -1;
	}

	public static bool IsPopUpPlayReady(int levelId)
	{
		if (levelId != -1)
		{
			LevelData levelById = GameData.Instance.GetLevelById(levelId);
			bool flag = HasEnoughStorageSpace((ulong)(GameData.Instance.GetSceneBundle(levelById.SceneName).Size * 5));
			if (levelById != null && ServiceLocator.Instance.LoadingManager.IsDownloadLevelRequired(levelById.SceneName) && flag)
			{
				if (!ServiceLocator.Instance.LoadingManager.IsDownloading(levelById.SceneName))
				{
					ServiceLocator.Instance.LoadingManager.StartDownload(levelById.SceneName, true);
				}
				UIController.Instance.Push(POPUP_TYPE.DOWNLOADING_LEVEL);
				return false;
			}
			if (!flag)
			{
				SharedDataDragon.Instance.nodeMapPopUpController.ShowAppearPopUpInformation(PopUpEffectInformation.TypeInformation.NotEnoughDiskSpace);
				return false;
			}
		}
		return true;
	}

	public static void NGUIUnloadSceneFix(Scene scene)
	{
		NUIChangeSceneUIDrawCallFix(scene, UIDrawCall.activeList);
		NUIChangeSceneUIDrawCallFix(scene, UIDrawCall.inactiveList);
	}

	private static void NUIChangeSceneUIDrawCallFix(Scene scene, BetterList<UIDrawCall> drawCallList)
	{
		if (!scene.IsValid() || drawCallList == null)
		{
			return;
		}
		for (int i = 0; i < drawCallList.size; i++)
		{
			if (drawCallList[i] != null && drawCallList[i].gameObject != null)
			{
				SceneManager.MoveGameObjectToScene(drawCallList[i].gameObject, scene);
			}
		}
	}

	public static IEnumerator UnloadAssets(Action callback = null)
	{
#if UNITY_EDITOR
		int traceYield = DL_LevelMakerStartupTrace.Begin("unload_unused.initial_frame_yield", "runtime", "unload");
#endif
		yield return null;
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceYield);
		int traceUnload = DL_LevelMakerStartupTrace.Begin("unload_unused.request_to_completion", "runtime", "unload");
#endif
		AsyncOperation asyncOp = Resources.UnloadUnusedAssets();
		while (!asyncOp.isDone)
		{
			yield return null;
		}
#if UNITY_EDITOR
		DL_LevelMakerStartupTrace.End(traceUnload);
#endif
		if (callback != null)
		{
#if UNITY_EDITOR
			int traceCallback = DL_LevelMakerStartupTrace.Begin("unload_unused.completion_callback", "runtime", "unload");
#endif
			callback();
#if UNITY_EDITOR
			DL_LevelMakerStartupTrace.End(traceCallback);
#endif
		}
	}

	public static void DeactivateRootGameObjects(Scene scene)
	{
		if (scene.IsValid())
		{
			GameObject[] rootGameObjects = scene.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				rootGameObjects[i].SetActive(false);
			}
		}
	}

	public static void FindAndRemoveRecursive<T>(Transform t)
	{
		if (t.GetComponent<T>() != null)
		{
			t.gameObject.Destroy();
			return;
		}
		for (int i = 0; i < t.childCount; i++)
		{
			FindAndRemoveRecursive<T>(t.GetChild(i));
		}
	}

	public static bool HasEnoughStorageSpace(ulong uspace)
	{
		return true;
	}

	public static void AddPerformanceInfo()
	{
	}

	public static void RemovePerformanceInfo()
	{
	}
}
