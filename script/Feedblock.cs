using Godot;

namespace DoomSlinger;

public partial class Feedblock : Node2D
{
    [Export] private Sprite2D colourSprite;
    [Export] private RichTextLabel priceText;
    [Export] private RichTextLabel lengthText;
    [Export] private HSlider politicalSlider;
    [Export] private InterestsDisplay interestsDisplay;
    private BlockData blockData;
    public BlockData BlockData {
        get => blockData;
        set
        {
            blockData = value;
            SetColour(new Color(0.7f, 0.7f, 0.7f));
            priceText.Text = $"${blockData.Price}";
            lengthText.Text = $"{blockData.Length:0}s";
            politicalSlider.Value = blockData.PoliticalLeaning;
            interestsDisplay.UpdateDisplay(blockData.ContentTypes);
        }
    }

    public override void _Ready()
    {
        colourSprite.SetInstanceShaderParameter("flicker_seed", (float)GD.RandRange(0, 1000));
        Visible = false;
    }

    public void SetColour(float r, float g, float b, float a)
    {
        var newColour = new Color(r,g,b,a);
        colourSprite.Modulate = newColour;
    }

    public void SetColour(Color color)
    {
        colourSprite.Modulate = color;
    }

    public Color GetColour()
    {
        return colourSprite.Modulate;
    }

    public void Reset(BlockData newBlockData)
    {
        if (newBlockData != null)
        {
            BlockData = newBlockData;
            Visible = true;
        }
        else
        {
            Visible = false;
        }
    }
}
