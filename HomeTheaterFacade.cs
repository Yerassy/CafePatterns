public class HomeTheaterFacade
{
    private AudioSystem _audio;
    private VideoProjector _projector;
    private LightingSystem _lighting;

    public HomeTheaterFacade(AudioSystem audio, VideoProjector projector, LightingSystem lighting)
    {
        _audio = audio;
        _projector = projector;
        _lighting = lighting;
    }

    public void WatchMovie()
    {
        Console.WriteLine("Preparing to watch a movie...");
        _lighting.Dim();
        _projector.On();
        _projector.SetSource("HDMI");
        _audio.On();
        _audio.SetVolume(15);
        Console.WriteLine("Movie started!");
    }

    public void EndMovie()
    {
        Console.WriteLine("Shutting down movie theater...");
        _lighting.On();
        Console.WriteLine("Movie ended.");
    }
}
