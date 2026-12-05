namespace RideSafe.Module01
{
    /// <summary>
    /// Quien hace sonar un <see cref="Module01Cue"/>. En la escena, <see cref="SoundSystemSfxPlayer"/>
    /// sobre el <c>SoundEnviorementManager</c> que ya existe; en los tests, un fake que cuenta.
    /// </summary>
    public interface ISfxPlayer
    {
        void Play(Module01Cue cue);
    }
}
