using Godot;
using MiniGolf.Misc;
using static Godot.GD;

namespace MiniGolf.Scripts;

public partial class Dialog : Panel
{
    [Signal]
    public delegate void BackRequestEventHandler();

    [Signal]
    public delegate void SaveRequestEventHandler();

    private Button backBtn,
        saveBtn;

    private AudioStreamPlayer acceptSFX,
        discardSFX;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        acceptSFX = GetNode<AudioStreamPlayer>("Accept");
        discardSFX = GetNode<AudioStreamPlayer>("Discard");

        var container = GetNode<HBoxContainer>("Outerpanel/InnerContainer/ConfirmCotainer");

        saveBtn = container.GetNode<Button>("Yes");
        saveBtn.Pressed += HandleSave;

        backBtn = container.GetNode<Button>("No");
        backBtn.Pressed += HandleBack;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    private void HandleSave()
    {
        acceptSFX.Play();
        EmitSignal(SignalName.SaveRequest);
    }

    private void HandleBack()
    {
        discardSFX.Play();
        EmitSignal(SignalName.BackRequest);
    }
}
