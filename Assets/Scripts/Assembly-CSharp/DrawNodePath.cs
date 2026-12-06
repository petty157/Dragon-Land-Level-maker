using System.Collections.Generic;
using UnityEngine;

public class DrawNodePath : MonoBehaviour
{
	private int _currentIndex;

	private float _elapsed;

	private LineRenderer _lineRenderer;

	private List<Vector3> _targets = new List<Vector3>();

	private void SetupVertexs(Transform rootNode)
	{
		for (int i = 0; i < rootNode.childCount; i++)
		{
			_targets.Add(rootNode.GetChild(i).position);
		}
	}

	private LineRenderer GetLineRenderer(Transform rootNode)
	{
		LineRenderer lineRenderer = rootNode.gameObject.GetComponent<LineRenderer>();
		if (lineRenderer == null)
		{
			lineRenderer = rootNode.gameObject.AddComponent<LineRenderer>();
		}
		return lineRenderer;
	}

	public void Init(Transform rootNode, bool completed)
	{
		if (rootNode.childCount == 1)
		{
			base.enabled = false;
			return;
		}
		SetupVertexs(rootNode);
		_lineRenderer = GetLineRenderer(rootNode);
		_lineRenderer.SetWidth(0.05f, 0.05f);
		_lineRenderer.SetColors(Color.yellow, Color.yellow);
		_lineRenderer.material = new Material(Shader.Find("Unlit/Text"));
		_lineRenderer.useWorldSpace = true;
		if (completed)
		{
			_lineRenderer.SetVertexCount(rootNode.childCount);
			for (int i = 0; i < rootNode.childCount; i++)
			{
				_lineRenderer.SetPosition(i, _targets[i]);
			}
			Object.Destroy(this);
		}
		else
		{
			_currentIndex = 1;
			_lineRenderer.SetVertexCount(_currentIndex + 1);
			_lineRenderer.SetPosition(0, _targets[0]);
			_lineRenderer.SetPosition(1, _targets[0]);
		}
	}

	private void Update()
	{
		float num = Time.deltaTime * 0.5f;
		_elapsed += num;
		Animate(_currentIndex, _elapsed);
		if (_elapsed > 1f)
		{
			_elapsed = 0f;
			_currentIndex++;
			if (_currentIndex < _targets.Count)
			{
				_lineRenderer.SetVertexCount(_currentIndex + 1);
				Animate(_currentIndex, num);
			}
			else
			{
				Object.Destroy(this);
			}
		}
	}

	private void Animate(int index, float step)
	{
		Vector3 position = Vector3.Lerp(_targets[index - 1], _targets[index], step);
		_lineRenderer.SetPosition(index, position);
	}
}
