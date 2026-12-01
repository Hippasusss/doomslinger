using Godot;

namespace DoomSlinger;

public partial class MatrixCell : Panel
{
    [Export] private Button button;
    [Export] private RichTextLabel text;
    [Export] private Control SelectionNumber;
    [Export] private AnimationPlayer animationPlayer;
    private Panel border;
    private RichTextLabel borderNumberText;
    private (Color color, string text) resetData;

    public Button Button {get => button;}
    public RichTextLabel Text {get => text;}

    public override void _Ready()
    {
        border = SelectionNumber.GetChild(0) as Panel; 
        borderNumberText = SelectionNumber.GetChild(1) as RichTextLabel; 
        resetData.color = Color;
        resetData.text = Text.Text;
    }
    private Tween colorTween;
    private Tween expiryTween;
    public Color Color
    {
        get => button.SelfModulate;
        set
        {
            colorTween?.Kill();
            colorTween = CreateTween();
            colorTween.TweenProperty(button, "self_modulate", value, 0.5f);
        }
    }

    public void SetColor(Color newColor, float tweenTime = 0)
    {
        colorTween?.Kill();
        colorTween = CreateTween();
        colorTween.TweenProperty(button, "self_modulate", newColor, tweenTime);
    }

    public void HideSelectionNumber(bool hide = true)
    {
        SelectionNumber.Visible = !hide;
    }

    public void SetSelectionNumber(int number, Color color)
    {
        borderNumberText.Text = number.ToString();
        border.Modulate = color;
    }

    public void Flash(bool shouldFlash)
    {
        if(shouldFlash)
        {
            animationPlayer.Play("Flash");
        }
        else
        {
            animationPlayer.Stop();
        }
    }

    public void PulseExpiry()
    {
        expiryTween?.Kill();
        Modulate = new Color(Modulate, 0f);

        expiryTween = CreateTween();
        expiryTween.TweenInterval(0.3f);
        expiryTween.TweenCallback(Callable.From(() => Modulate = new Color(Modulate, 1f)));
    }

    public void Reset()
    {
        colorTween?.Kill();
        expiryTween?.Kill();
        Modulate = new Color(Modulate, 1f);
        Color = resetData.color;
        text.Text = resetData.text;
        HideSelectionNumber(true);
        animationPlayer.Stop();
    }
}
