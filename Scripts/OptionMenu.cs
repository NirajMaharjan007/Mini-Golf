using System;
using Godot;
using MiniGolf.Misc;
using static Godot.GD;

namespace MiniGolf.Scripts;

public partial class OptionMenu : Control
{
    private bool sfxEnabled,
        bgmEnabled;

    private int windStrengthLevel;

    private AudioStreamPlayer clickSFX,
        backSFX,
        acceptSFX,
        discardSFX;

    private OptionButton windStrength;

    private CheckButton sfxBtn,
        bgmBtn;

    private Button saveBtn,
        backBtn;

    private Label sfxLabel,
        bgmLabel;

    private Dialog dialog;
    private CanvasLayer dialogCanvas;

    public override void _EnterTree()
    {
        base._EnterTree();

        Configuration.Load();

        Print(
            $"Option BGM={Configuration.BGMEnabled} + SFX={Configuration.SFXEnabled} + "
                + $"Wind-Strength={Configuration.WindStrength}"
        );

        sfxEnabled = Configuration.SFXEnabled;
        bgmEnabled = Configuration.BGMEnabled;

        dialogCanvas = GetNode<CanvasLayer>("CanvasLayer");
        dialogCanvas.Visible = false;

        dialog = dialogCanvas.GetNode<Dialog>("Dialog");
        dialog.BackRequest += OnBackDialog;
        dialog.SaveRequest += OnSaveRequest;
    }

    // Called when the node enters the scene tree for the first time.

    public override void _Ready()
    {
        clickSFX = GetNode<AudioStreamPlayer>("Click");
        acceptSFX = GetNode<AudioStreamPlayer>("Accept");
        discardSFX = GetNode<AudioStreamPlayer>("Discard");
        backSFX = GetNode<AudioStreamPlayer>("Back");

        var optionBtnContainer = GetNode<HBoxContainer>(
            "Panel/PanelContainer/InnerContainer/BtnContainer"
        );

        saveBtn = optionBtnContainer.GetNode<Button>("Save");
        saveBtn.Pressed += HandleSave;

        backBtn = optionBtnContainer.GetNode<Button>("Back");
        backBtn.Pressed += HandleBack;

        windStrength = GetNode<OptionButton>(
            "Panel/PanelContainer/InnerContainer/MainContainer/WindContainer/OptionButton"
        );

        var addedLabels = new System.Collections.Generic.HashSet<string>();

        foreach (
            Settings.WindStrength strength in System.Enum.GetValues(typeof(Settings.WindStrength))
        )
        {
            // Use your existing switch statement to get the label
            string label = Settings.GetWindStrengthText(strength);

            if (!addedLabels.Add(label)) // Add returns false if it already exists
                continue;

            // Add item: Label on screen, Enum int value as the ID
            windStrength.AddItem(label, (int)strength);
        }

        var sfxContainer = GetNode<HBoxContainer>(
            "Panel/PanelContainer/InnerContainer/MainContainer/SFXContainer"
        );

        sfxLabel = sfxContainer.GetNode<Label>("BtnContainer/Label");
        sfxLabel.Text = sfxEnabled ? "YES" : "NO";

        sfxBtn = sfxContainer.GetNode<CheckButton>("BtnContainer/CheckButton");
        sfxBtn.ButtonPressed = sfxEnabled;
        sfxBtn.Pressed += () =>
        {
            sfxLabel.Text = sfxBtn.ButtonPressed ? "YES" : "NO";
            sfxEnabled = sfxBtn.ButtonPressed is true; //Strongly Aggreed

            if (sfxEnabled)
            {
                discardSFX.Stop();
                acceptSFX.Play();
            }
            else
            {
                acceptSFX.Stop();
                discardSFX.Play();
            }
        };

        var bgmContainer = GetNode<HBoxContainer>(
            "Panel/PanelContainer/InnerContainer/MainContainer/BGMContainer"
        );

        bgmLabel = bgmContainer.GetNode<Label>("BtnContainer/Label");
        bgmLabel.Text = bgmEnabled ? "YES" : "NO";

        bgmBtn = bgmContainer.GetNode<CheckButton>("BtnContainer/CheckButton");
        bgmBtn.ButtonPressed = bgmEnabled;
        bgmBtn.Pressed += () =>
        {
            bgmLabel.Text = bgmBtn.ButtonPressed ? "YES" : "NO";
            bgmEnabled = bgmBtn.ButtonPressed is true; //Strongly Aggreed

            if (bgmEnabled)
            {
                discardSFX.Stop();
                acceptSFX.Play();
            }
            else
            {
                acceptSFX.Stop();
                discardSFX.Play();
            }
        };

        windStrength.Selected = Configuration.WindStrength;
        windStrength.ItemSelected += OnWindSelection;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta) { }

    private async void HandleBack()
    {
        backSFX.Play();
        await SceneManager.ChangeScene("res://Scenes/Menu/Menu.tscn");
    }

    private void OnBackDialog()
    {
        dialogCanvas.Visible = false;
        backSFX.Play();
    }

    private async void OnSaveRequest()
    {
        try
        {
            Configuration.SetSFX(sfxEnabled);
            Configuration.SetBGM(bgmEnabled);
            Configuration.SetWindStrength(windStrengthLevel);

            bool saved = Configuration.SaveSettings();
            if (!saved)
                _ = new Exception("Settings failed to save....!!!");

            clickSFX.Play(); // play BEFORE scene change

            await SceneManager.ChangeScene("res://Scenes/Menu/Menu.tscn");
        }
        catch (Exception ex)
        {
            PrintErr("Error " + ex.Message);
            PushError(ex.Source ?? "unknown");
        }
    }

    private void HandleSave()
    {
        dialogCanvas.Visible = true;
        clickSFX.Play();
    }

    private void OnWindSelection(long index)
    {
        acceptSFX.Play();
        Print($"index {index} + item-name {windStrength.GetItemText((int)index)}");
        windStrengthLevel = (int)index;
    }
}
