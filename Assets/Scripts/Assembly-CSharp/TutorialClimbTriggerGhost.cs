using UnityEngine;

public class TutorialClimbTriggerGhost : MonoBehaviour
{
	private bool _firstEnter = true;

	private GameObject ghost;

	private DragonGhostCharacterController _dGCC;

	private void Start()
	{
		ghost = Object.Instantiate(Resources.Load("PlayerDragonGhostEarthSmall"), base.transform.GetChild(0).position, base.transform.GetChild(0).rotation) as GameObject;
		_dGCC = ghost.GetComponent<DragonGhostCharacterController>();
		ghost.transform.localScale = Vector3.zero;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _firstEnter)
		{
			_firstEnter = false;
			_dGCC.Init(base.transform, true);
		}
	}
}
