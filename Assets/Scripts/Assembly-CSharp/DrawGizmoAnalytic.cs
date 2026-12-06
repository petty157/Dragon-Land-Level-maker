using System.Collections.Generic;
using UnityEngine;

public class DrawGizmoAnalytic : MonoBehaviour
{
	public Dictionary<string, CoordenadeAnalytics> coordenades = new Dictionary<string, CoordenadeAnalytics>();

	public int numHits;

	public bool Selected;

	public Color colorMin = Color.blue;

	public Color colorMax = Color.red;

	public Color colorSearch = Color.yellow;

	public int maxHitsDone = 1;

	public bool OnlyDeath;

	public string CubeZone = string.Empty;

	public int SizeCubes = 5;
}
