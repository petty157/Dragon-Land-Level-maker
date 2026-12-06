using System.Collections.Generic;
using UnityEngine;

public class StackableEnemy : MonoBehaviour
{
	[HideInInspector]
	public List<ElementValues> Elements = new List<ElementValues>();

	[SerializeField]
	public ElementValues _first;

	private int _currentRoamDest;

	public ColumnOrientation orientation;

	public bool FollowBaseOrientation;

	public bool useRoamBehaviour;

	public BehaviourRoamType RoamBehaviourRoamType = BehaviourRoamType.LOOP;

	public Transform RoamRoamPositions;

	public bool RoamRandomPath;

	public float RoamRoamSpeed = 1.5f;

	public float RoamWaitTime = 1f;

	public GameObject RoamRoamArround;

	public float RoamRoamRadius = 3f;

	public GameObject Roam_goToFollow;

	private bool _firstUpdate = true;

	private Dictionary<int, Vector3> _initialPositions;

	public int CurrentRoamDest
	{
		get
		{
			return _currentRoamDest;
		}
		set
		{
			_currentRoamDest = value;
		}
	}

	private void Start()
	{
		if (orientation == ColumnOrientation.HORIZONTAL)
		{
			SetInitialPositions();
		}
		EnemyBehavior[] componentsInChildren = GetComponentsInChildren<EnemyBehavior>();
		EnemyBehavior[] array = componentsInChildren;
		foreach (EnemyBehavior enemyBehavior in array)
		{
			enemyBehavior.CanFall = false;
		}
	}

	private void Update()
	{
		if (!_firstUpdate)
		{
			return;
		}
		_firstUpdate = false;
		Elements.Clear();
		for (int i = 0; i < base.transform.childCount; i++)
		{
			if (!base.transform.GetChild(i).gameObject.activeSelf)
			{
				continue;
			}
			VirtualPosition virtualPosition = null;
			IElementPosition elementPosition = null;
			StackableElement componentInChildren = base.transform.GetChild(i).gameObject.GetComponentInChildren<StackableElement>();
			if (componentInChildren != null)
			{
				componentInChildren.StackableEnemy = this;
				virtualPosition = base.transform.GetChild(i).gameObject.GetComponentInChildren<VirtualPosition>();
				elementPosition = ((componentInChildren.GetStackElement() != StackableElementType.ENEMY) ? ((orientation != ColumnOrientation.VERTICAL) ? ((IElementPosition)base.transform.GetChild(i).gameObject.AddComponent<RowItemPosition>()) : ((IElementPosition)base.transform.GetChild(i).gameObject.AddComponent<ColumnItemPosition>())) : ((orientation != ColumnOrientation.VERTICAL) ? ((IElementPosition)base.transform.GetChild(i).gameObject.AddComponent<RowEnemyPosition>()) : ((IElementPosition)base.transform.GetChild(i).gameObject.AddComponent<ColumnEnemyPosition>())));
				if (elementPosition != null)
				{
					elementPosition.InitialPos = i;
					ElementValues item = new ElementValues(elementPosition, elementPosition.gameObject, virtualPosition);
					Elements.Add(item);
				}
			}
			IEnemy component = base.transform.GetChild(i).gameObject.GetComponent<IEnemy>();
			if ((bool)component && (bool)component.GetComponent<EnemyWalker>())
			{
				component._behaviorController.StunnedBehavior = null;
			}
		}
		InitializeValues();
		for (int j = 0; j < Elements.Count; j++)
		{
			Elements[j]._element.SetValues();
			Elements[j]._element.InitializeFirstPosition();
		}
	}

	public Vector3 GetPositionForSnakePosition(int pos)
	{
		return _initialPositions[pos];
	}

	private void SetInitialPositions()
	{
		float num = 1.5f;
		_initialPositions = new Dictionary<int, Vector3>();
		int childCount = base.transform.childCount;
		int num2 = 0;
		for (int i = 0; i < childCount; i++)
		{
			if (i == 0)
			{
				_initialPositions[i] = GetPathPoint(0);
				num2--;
				continue;
			}
			Vector3 vector = _initialPositions[i - 1];
			float num3 = Vector3.Distance(vector, GetPathPoint(num2));
			if (num3 > num)
			{
				_initialPositions[i] = Vector3.MoveTowards(vector, GetPathPoint(num2), num);
				continue;
			}
			_initialPositions[i] = Vector3.MoveTowards(GetPathPoint(num2), GetPathPoint(num2 - 1), num - num3);
			num2--;
		}
	}

	private Vector3 GetPathPoint(int child)
	{
		while (child < 0)
		{
			child += RoamRoamPositions.childCount;
		}
		return RoamRoamPositions.GetChild(child).position;
	}

	private void InitializeValues()
	{
		Elements.RemoveAll((ElementValues o) => o == null);
		ElementValues previous = new ElementValues();
		ElementValues next = new ElementValues();
		for (int num = 0; num < Elements.Count; num++)
		{
			if (Elements[num] != null)
			{
				if (num < Elements.Count - 1)
				{
					next = Elements[num + 1];
				}
				Elements[num]._element.Init(this, previous, Elements[num], next, FollowBaseOrientation);
				previous = Elements[num];
				next = new ElementValues();
			}
		}
		if (Elements.Count > 0)
		{
			_first = Elements[0];
		}
	}

	public void DestroyElement(GameObject gameObject)
	{
		if (!(gameObject != null))
		{
			return;
		}
		IElementPosition component = gameObject.GetComponent<IElementPosition>();
		if (!(component != null))
		{
			return;
		}
		switch (component._elementPosition)
		{
		case ElementPosition.FIRST:
			if (component._next._element != null)
			{
				_first = component._next;
				component._next._element.UpdateFirst(component._previous, true);
			}
			break;
		case ElementPosition.MIDDLE:
			if (component._previous._element != null)
			{
				component._previous._element.UpdatePrevious(component._next);
			}
			if (component._next._element != null)
			{
				component._next._element.UpdateNext(component._previous, true);
			}
			break;
		case ElementPosition.LAST:
			if (component._previous._element != null)
			{
				component._previous._element.UpdatePrevious(component._next);
			}
			break;
		}
		component.transform.parent = null;
		Object.Destroy(component);
		if (base.transform.childCount == 0)
		{
			Object.Destroy(base.gameObject);
		}
	}
}
