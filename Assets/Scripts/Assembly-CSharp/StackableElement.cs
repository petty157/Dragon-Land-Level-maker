using UnityEngine;

public class StackableElement : MonoBehaviour
{
	[HideInInspector]
	public StackableEnemy StackableEnemy;

	public virtual StackableElementType GetStackElement()
	{
		return StackableElementType.NONE;
	}

	public bool IsStackEnemy()
	{
		return StackableEnemy != null;
	}

	public bool IsVerticalStackEnemy()
	{
		return StackableEnemy != null && StackableEnemy.orientation == ColumnOrientation.VERTICAL;
	}

	public bool IsHorizontalStackEnemy()
	{
		return StackableEnemy != null && StackableEnemy.orientation == ColumnOrientation.HORIZONTAL;
	}

	public bool CanChangeBehaviourState()
	{
		return !IsHorizontalStackEnemy();
	}
}
