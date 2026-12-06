using UnityEngine;

public class GhostPath : MonoBehaviour
{
	public enum StateGhost
	{
		WAIT_START = 0,
		WALK = 1,
		WAIT = 2,
		JUMP = 3,
		CLIMB = 4,
		EXIT_CLIMB = 5,
		IN_AIR = 6,
		END = 7
	}

	public StateGhost State;

	public float time = 2f;

	private void Start()
	{
	}
}
