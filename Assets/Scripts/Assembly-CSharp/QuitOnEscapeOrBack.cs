using UnityEngine;

public class QuitOnEscapeOrBack : MonoBehaviour
{
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (UIController.Instance != null && UIController.Instance.GetTopView() != null)
			{
				return;
			}
			if (NodemapScenesController.Instance != null)
			{
				NodemapScenesController.Instance.OnBack();
			}
		}
	}
}
