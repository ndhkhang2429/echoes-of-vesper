namespace EchoGame.Core.Scenes
{
    /// <summary>Loads scenes behind a fade to black.</summary>
    public interface ISceneService
    {
        /// <summary>True from the start of the fade out until the fade in has finished.</summary>
        bool IsTransitioning { get; }

        /// <summary>
        /// Fades out, loads the scene (replacing the current one), then fades in.
        /// <paramref name="scene"/> is a scene name ("Level_1-2") or an asset path
        /// ("Assets/_Project/Scenes/Levels/Level_1-2.unity"). Ignored while a transition is running.
        /// </summary>
        void LoadScene(string scene);

        /// <summary>Loads the active scene again from disk, with the same fade.</summary>
        void ReloadActiveScene();
    }
}
