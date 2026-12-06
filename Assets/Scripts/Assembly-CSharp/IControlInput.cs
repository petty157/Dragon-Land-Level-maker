public interface IControlInput
{
	bool Pressed { get; }

	bool JustPressed { get; }

	bool JustReleased { get; }
}
