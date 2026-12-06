public class CinematicScenesData
{
	public int IdCinematic { get; private set; }

	public int IdLevel { get; private set; }

	public string EpisodeId { get; private set; }

	public string SceneName { get; private set; }

	public CinematicScenesData(int idCinematic, int idLevel, string episodeId, string sceneName)
	{
		IdCinematic = idCinematic;
		IdLevel = idLevel;
		EpisodeId = episodeId;
		SceneName = sceneName;
	}
}
