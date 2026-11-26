using Godot;

namespace DoomSlinger;

public partial class FeedDataDisplay : Control, IDisplay
{
    public bool Enabled { get; set; }

    public override void _Ready() { }

    public void UpdateDisplay(Human human) { }

    public void ToggleOnOff(bool onOff)
    {
        if (!onOff)
        {
        }
    }
}
