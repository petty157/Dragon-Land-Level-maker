using System.Collections.Generic;
using UnityEngine;

public class StreamTrigger : MonoBehaviour
{
	public bool StartLoaded;

	public Transform parentObject;

	public List<Transform> extraParentObjects;

	private bool _isActive;

	private MeshRenderer _renderer;

	private void Start()
	{
		_renderer = GetComponent<MeshRenderer>();
		if ((bool)_renderer)
		{
			_renderer.enabled = false;
		}
		if (parentObject == null)
		{
			parentObject = base.transform;
		}
		StreamedZone.SetStreamZone(parentObject.gameObject, this, StartLoaded);
		foreach (Transform extraParentObject in extraParentObjects)
		{
			StreamedZone.SetStreamZone(extraParentObject.gameObject, this, StartLoaded);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (_isActive || !other.CompareTag("Player"))
		{
			return;
		}
		_isActive = true;
		StreamedZone.SetZoneEnabled(parentObject.gameObject, this, _isActive);
		foreach (Transform extraParentObject in extraParentObjects)
		{
			StreamedZone.SetZoneEnabled(extraParentObject.gameObject, this, _isActive);
		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (!_isActive || !other.CompareTag("Player"))
		{
			return;
		}
		_isActive = false;
		StreamedZone.SetZoneEnabled(parentObject.gameObject, this, _isActive);
		foreach (Transform extraParentObject in extraParentObjects)
		{
			StreamedZone.SetZoneEnabled(extraParentObject.gameObject, this, _isActive);
		}
	}
}
