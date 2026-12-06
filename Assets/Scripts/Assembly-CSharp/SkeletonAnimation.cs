using System;
using Spine;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Spine/SkeletonAnimation")]
public class SkeletonAnimation : SkeletonRenderer, ISkeletonAnimation
{
	public Spine.AnimationState state;

	[SerializeField]
	private string _animationName;

	[Tooltip("Whether or not an animation should loop. This only applies to the initial animation specified in the inspector, or any subsequent Animations played through .AnimationName. Animations set through state.SetAnimation are unaffected.")]
	public bool loop;

	[Tooltip("The rate at which animations progress over time. 1 means 100%. 0.5 means 50%.")]
	public float timeScale = 1f;

	public Skeleton Skeleton
	{
		get
		{
			return skeleton;
		}
	}

	public string AnimationName
	{
		get
		{
			if (!valid)
			{
				Debug.LogWarning("You tried access AnimationName but the SkeletonAnimation was not valid. Try checking your Skeleton Data for errors.");
				return null;
			}
			TrackEntry current = state.GetCurrent(0);
			return (current != null) ? current.Animation.Name : null;
		}
		set
		{
			if (!(_animationName == value))
			{
				_animationName = value;
				if (!valid)
				{
					Debug.LogWarning("You tried to change AnimationName but the SkeletonAnimation was not valid. Try checking your Skeleton Data for errors.");
				}
				else if (value == null || value.Length == 0)
				{
					state.ClearTrack(0);
				}
				else
				{
					state.SetAnimation(0, value, loop);
				}
			}
		}
	}

	public event UpdateBonesDelegate UpdateLocal
	{
		add
		{
			this._UpdateLocal = (UpdateBonesDelegate)Delegate.Combine(this._UpdateLocal, value);
		}
		remove
		{
			this._UpdateLocal = (UpdateBonesDelegate)Delegate.Remove(this._UpdateLocal, value);
		}
	}

	public event UpdateBonesDelegate UpdateWorld
	{
		add
		{
			this._UpdateWorld = (UpdateBonesDelegate)Delegate.Combine(this._UpdateWorld, value);
		}
		remove
		{
			this._UpdateWorld = (UpdateBonesDelegate)Delegate.Remove(this._UpdateWorld, value);
		}
	}

	public event UpdateBonesDelegate UpdateComplete
	{
		add
		{
			this._UpdateComplete = (UpdateBonesDelegate)Delegate.Combine(this._UpdateComplete, value);
		}
		remove
		{
			this._UpdateComplete = (UpdateBonesDelegate)Delegate.Remove(this._UpdateComplete, value);
		}
	}

	protected event UpdateBonesDelegate _UpdateLocal;

	protected event UpdateBonesDelegate _UpdateWorld;

	protected event UpdateBonesDelegate _UpdateComplete;

	public static SkeletonAnimation AddToGameObject(GameObject gameObject, SkeletonDataAsset skeletonDataAsset)
	{
		return SkeletonRenderer.AddSpineComponent<SkeletonAnimation>(gameObject, skeletonDataAsset);
	}

	public static SkeletonAnimation NewSkeletonAnimationGameObject(SkeletonDataAsset skeletonDataAsset)
	{
		return SkeletonRenderer.NewSpineGameObject<SkeletonAnimation>(skeletonDataAsset);
	}

	public override void Reset()
	{
		base.Reset();
		if (valid)
		{
			state = new Spine.AnimationState(skeletonDataAsset.GetAnimationStateData());
			if (_animationName != null && _animationName.Length > 0)
			{
				state.SetAnimation(0, _animationName, loop);
				Update(0f);
			}
		}
	}

	public virtual void Update()
	{
		Update(Time.deltaTime);
	}

	public virtual void Update(float deltaTime)
	{
		if (valid)
		{
			deltaTime *= timeScale;
			skeleton.Update(deltaTime);
			state.Update(deltaTime);
			state.Apply(skeleton);
			if (this._UpdateLocal != null)
			{
				this._UpdateLocal(this);
			}
			skeleton.UpdateWorldTransform();
			if (this._UpdateWorld != null)
			{
				this._UpdateWorld(this);
				skeleton.UpdateWorldTransform();
			}
			if (this._UpdateComplete != null)
			{
				this._UpdateComplete(this);
			}
		}
	}
}
