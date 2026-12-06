using System;
using System.Collections;
using UnityEngine;

public class BossEarthBig : MonoBehaviour
{
	private const float kThresholdDistance = 0.35f;

	private const float roamSpeed = 1f;

	private const float followSpeed = 3f;

	private const float kRotationSmooth = 2.5f;

	private const float VisionDistance = 10f;

	private const float SenseDistance = 2f;

	private const float kAttackTreshold = 2f;

	public ProxyPlayer _player;

	public Transform RoamCenter;

	public float RoamRadius = 5f;

	public int RewardCoins = 50;

	private CharacterController _charController;

	private Vector3 _currentDest;

	private Vector3 _movementVector = Vector3.zero;

	private bool _quiet = true;

	private bool _dead;

	private bool _following;

	private bool _surprised;

	private bool _attacking;

	private GameObject _particleFollow;

	private int _hitPoints = 5;

	private AttackHitbox _tailHitbox;

	private void Awake()
	{
		_particleFollow = UnityEngine.Object.Instantiate(ResourcesEx.Load(ResourcesFolderPathHelper.GetFullPath("admiracion", ResourcesFolderPathHelper.ENEMY_PARTICLES))) as GameObject;
		_particleFollow.transform.parent = base.transform;
		_particleFollow.transform.localPosition = Vector3.zero + Vector3.up * 3f;
		_particleFollow.SetActive(false);
	}

	private void Start()
	{
		_charController = GetComponent<CharacterController>();
		_tailHitbox = base.transform.Find("TailHitbox").GetComponent<AttackHitbox>();
		_tailHitbox._enemy = base.gameObject;
		_currentDest = RoamCenter.position;
		_quiet = false;
	}

	private void Update()
	{
		if (!_quiet && !_dead)
		{
			if (_following)
			{
				checkFollowPlayer();
				if (!_following)
				{
					GetComponent<Animator>().SetFloat("Speed", 1f);
					GetComponent<Animator>().SetTrigger("Alert");
					GetSurprised();
				}
			}
			if (!_following)
			{
				checkFollowPlayer();
				if (_following)
				{
					GetComponent<Animator>().SetTrigger("Alert");
					GetComponent<Animator>().SetFloat("Speed", 10f);
					GetSurprised();
					_particleFollow.SetActive(true);
				}
			}
			checkFollowPlayer();
			if (!_following)
			{
				goNextRoamPoint();
				float num = Vector2.Distance(new Vector2(base.transform.position.x, base.transform.position.z), new Vector2(_currentDest.x, _currentDest.z));
				if (num < 0.35f)
				{
					StartCoroutine(changeRoamDest());
				}
			}
			else
			{
				followPlayer();
			}
		}
		UpdateCharacterAnimation();
		_charController.Move(Vector3.down);
	}

	private void GetSurprised()
	{
		_surprised = true;
		StartCoroutine(NotSurprised(0.72f));
	}

	private IEnumerator NotSurprised(float surpriseTime)
	{
		yield return new WaitForSeconds(surpriseTime);
		_surprised = false;
		_particleFollow.SetActive(false);
	}

	private IEnumerator NotAttacking(float attackTime)
	{
		yield return new WaitForSeconds(attackTime);
		_attacking = false;
		_particleFollow.SetActive(false);
	}

	private void checkFollowPlayer()
	{
		if (findPlayer())
		{
			Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
			float num = Vector3.Distance(Vector3.zero, vector);
			float num2 = Vector3.Angle(base.transform.forward, vector);
			if (num < 2f || (num < 10f && num2 < 60f))
			{
				_following = true;
			}
			else
			{
				_following = false;
			}
		}
	}

	private void followPlayer()
	{
		if (!_surprised && !_attacking)
		{
			float num = Vector3.Distance(base.transform.position, _player.GetDragon().transform.position);
			if (num < 2f)
			{
				AttackTail();
				return;
			}
			Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
			vector.y = 0f;
			vector.Normalize();
			_movementVector = vector * 3f * Time.deltaTime;
			_charController.Move(_movementVector);
		}
	}

	private bool findPlayer()
	{
		if (_player != null)
		{
			GameObject gameObject = GameObject.FindGameObjectWithTag("Player");
			if ((bool)gameObject)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>());
				_player = proxyPlayer;
			}
		}
		return _player != null;
	}

	private void goNextRoamPoint()
	{
		if (!_surprised)
		{
			Vector3 vector = _currentDest - base.transform.position;
			vector.Normalize();
			_movementVector = vector * 1f * Time.deltaTime;
			_charController.Move(_movementVector);
		}
	}

	public void OnHitByJumpOver(Collider other)
	{
		if (!_dead && other.gameObject.tag == "Player")
		{
			_hitPoints--;
			other.GetComponent<DragonCharacterController>().GetCollisionController().HitEnemy(null);
			if (_hitPoints > 0)
			{
				GetComponent<Animator>().SetTrigger("Hurt");
				return;
			}
			_dead = true;
			GetComponent<Animator>().SetTrigger("Death");
			StartCoroutine(deathTrigger());
		}
	}

	private IEnumerator deathTrigger()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.ENEMY_STARS1, base.transform.position, Quaternion.identity);
		yield return new WaitForSeconds(2f);
		CreatureBlink eyes = GetComponent<CreatureBlink>();
		if ((bool)eyes)
		{
			eyes.OpenEyes = false;
			UnityEngine.Object.Destroy(eyes);
		}
		for (int i = 0; i < RewardCoins; i++)
		{
			GameObject coin = CherryPrefab.Spawn(base.transform.position + Vector3.up / 3f, false, null);
			ChestItemThrowPhysics citp = coin.gameObject.AddComponent<ChestItemThrowPhysics>();
			citp.TimeBeforeSpawning = (float)i * 0.1f;
			citp.RewardRadius = 3f;
		}
	}

	private void UpdateCharacterAnimation()
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		Vector2 movementVector = new Vector2(_movementVector.x, _movementVector.z);
		base.transform.rotation = Quaternion.Euler(eulerAngles.x, Mathf.Lerp(eulerAngles.y, GetDesiredYRotation(movementVector), 2.5f * movementVector.magnitude), eulerAngles.z);
	}

	private float GetDesiredYRotation(Vector2 movementVector)
	{
		Vector3 eulerAngles = base.transform.rotation.eulerAngles;
		if (movementVector != Vector2.zero)
		{
			float num = Mathf.Atan2(movementVector.x, movementVector.y) * 57.29578f;
			if (eulerAngles.y - num > 180f)
			{
				num += 360f;
			}
			if (num - eulerAngles.y > 180f)
			{
				eulerAngles.y += 360f;
			}
			return num;
		}
		return eulerAngles.y;
	}

	private IEnumerator changeRoamDest()
	{
		_quiet = true;
		GetComponent<Animator>().SetFloat("Speed", 0f);
		yield return new WaitForSeconds(UnityEngine.Random.Range(2f, 5f));
		float randAngle = UnityEngine.Random.Range(0f, (float)Math.PI * 2f);
		float randomDistance = UnityEngine.Random.Range(0f, RoamRadius);
		_currentDest.x = Mathf.Cos(randAngle) * randomDistance;
		_currentDest.z = Mathf.Sin(randAngle) * randomDistance;
		_quiet = false;
		GetComponent<Animator>().SetFloat("Speed", 1f);
	}

	private void AttackTail()
	{
		GetComponent<Animator>().SetTrigger("Attack");
		_attacking = true;
		StartCoroutine(NotAttacking(2f));
		StartCoroutine(AttackTailHitboxHandler());
	}

	private IEnumerator AttackTailHitboxHandler()
	{
		yield return new WaitForSeconds(0.7f);
		_tailHitbox.gameObject.SetActive(true);
		yield return new WaitForSeconds(0.4f);
		_tailHitbox.gameObject.SetActive(false);
	}

	private void OnDrawGizmos()
	{
		if ((bool)RoamCenter)
		{
			Gizmos.DrawWireSphere(RoamCenter.position, RoamRadius);
		}
	}
}
