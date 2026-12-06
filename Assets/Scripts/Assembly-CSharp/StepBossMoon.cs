using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StepBossMoon
{
	[SerializeField]
	public List<GameObject> GroundToBreak = new List<GameObject>();

	[SerializeField]
	public float RadiusToBreakGround = 10f;

	[SerializeField]
	public float TimeDelayStartAsteroids = 2f;

	[SerializeField]
	public float TimeMinBetweenAsteroids = 2f;

	[SerializeField]
	public float TimeMaxBetweenAsteroids = 3f;

	[SerializeField]
	public float TimeDashAttack = 2f;

	[SerializeField]
	public int NumberDashAttack = 4;

	[SerializeField]
	public float TimeBetweenDashes = 3f;

	[SerializeField]
	public float DelayDash = 2f;

	[SerializeField]
	public float PercentageAsteroids = 0.5f;

	[SerializeField]
	public int NumMaxAsteroid = 5;

	[SerializeField]
	public int NumAsteroidsBetweenBurst = 10;

	[SerializeField]
	public float WaitBetweenBurts = 5f;

	[SerializeField]
	public float ProjectileLifeTimeMax = 2f;

	[SerializeField]
	public float ProjectileLifeTimeMin = 2f;

	[SerializeField]
	public float DistanceToPredictionMovement;
}
