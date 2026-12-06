using System;

public class BeforeDestroy : EventArgs
{
	public IEnemy _enemy { get; set; }

	public BeforeDestroy(IEnemy enemy)
	{
		_enemy = enemy;
	}
}
