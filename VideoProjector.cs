public class VideoProjector
{
    public void On()
    {
        Console.WriteLine("Projector is ON");
    }

    public void SetSource(string source)
    {
        Console.WriteLine($"Video source set to {source}");
    }
}
