public class ItemCollected
{
	public int Id { get; private set; }

	public ResourceData Resource { get; private set; }

	public ItemCollected(int id, ResourceData resource)
	{
		Id = id;
		Resource = resource;
	}
}
