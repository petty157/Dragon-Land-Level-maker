using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ParabolicMovement : MonoBehaviour
{
	private DragonCharacterController _dcc;

	private Vector3 Start;

	private Vector3 Dest;

	private float Height;

	private float TravelTime;

	private float _time;

	private bool _moving;

	public void StartMovement(SpringParabolicParams spp)
	{
		RemoveOtherParabolicMovement();
		_dcc = GetComponent<DragonCharacterController>();
		_dcc.DragonInputsController.IgnoreInput = true;
		_dcc.DragonCollisionController.IsInmune = true;
		Start = base.transform.position;
		Dest = spp.Dest.transform.position;
		Height = spp.Height;
		TravelTime = spp.TravelTime;
		_time = 0f;
		_moving = true;
	}

	public void FinishMovement()
	{
		_dcc = GetComponent<DragonCharacterController>();
		_dcc.DragonInputsController.IgnoreInput = false;
		_dcc.DragonCollisionController.IsInmune = false;
		_dcc.DragonMovementController.SetYSpeed(0f);
		UnityEngine.Object.Destroy(this);
	}

	private void FixedUpdate()
	{
		if (_moving)
		{
			_time += Time.deltaTime;
			if (_time < TravelTime)
			{
				Vector3 pos = Vector3.Lerp(Start, Dest, _time / TravelTime);
				pos.y += Mathf.Sin((float)Math.PI * (_time / TravelTime)) * Height;
				_dcc.DragonMovementController.MoveDragonToPosition(pos);
			}
			else
			{
				_moving = false;
				FinishMovement();
			}
		}
	}

	private void RemoveOtherParabolicMovement()
	{
		List<ParabolicMovement> list = GetComponents<ParabolicMovement>().ToList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != this)
			{
				UnityEngine.Object.Destroy(list[i]);
			}
		}
	}
}
