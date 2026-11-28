// A gem: rare, falls a bit faster, and is worth 5 coins.
public class Gem : FallingObject
{
    public int value = 5;

    protected override void OnCaught()
    {
        GameManager.AddScore(value);
    }
}
