using Godot;
using MiniGolf.Misc;
using static Godot.GD;

namespace MiniGolf.Scripts;

public partial class Main : Node2D
{
    private Settings.WindStrength windStrengthLevel;
    private Camera2D camera;

    private Ball ball;

    private Label count,
        windLabel;

    private RichTextLabel windDirectionLabel;

    private Button pauseBtn,
        resetBtn;

    private CanvasLayer pauseCanvas,
        readyCanvas;

    private Pause pause;

    private AudioStreamPlayer2D windSFX,
        windSFX2;

    private RichTextLabel readyShotLabel;

    private bool _windApplied = false;

    private const float LoopStart = 1.15f,
        LoopEnd = 16.66f,
        CrossTime = 0.56f, // loop crossfade
        FadeTime = 0.80f; // wind fade in/out

    private float _master = 0f;
    private float _cross = 1f; // 1 = crossfade finished

    public override void _EnterTree()
    {
        base._EnterTree();

        GetTree().Paused = false;

        Configuration.Load();

        Settings.SetSFXMute(Configuration.SFXEnabled);
        Settings.SetBGMMute(Configuration.BGMEnabled);

        windStrengthLevel = System.Enum.IsDefined(
            typeof(Settings.WindStrength),
            Configuration.WindStrength
        )
            ? (Settings.WindStrength)Configuration.WindStrength
            : Settings.WindStrength.None;

        Print($"Main Here = BGM:{Configuration.BGMEnabled} SFX:{Configuration.SFXEnabled}");
    }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        base._Ready();

        windLabel = GetNode<Label>("CanvasLayer/Main/WindPanel/Panel/HBoxContainer/Count");
        windLabel.Text = Settings.GetWindStrengthText(windStrengthLevel);

        windDirectionLabel = GetNode<RichTextLabel>(
            "CanvasLayer/Main/WindPanel/Panel/HBoxContainer/WindDirection"
        );
        windDirectionLabel.Text = Settings.LeftArrow;

        windSFX = GetNode<AudioStreamPlayer2D>("WindSFX");
        windSFX.Finished += OnWindFinished; // loop safety net

        windSFX2 = GetNode<AudioStreamPlayer2D>("WindSFX2");

        if (!windSFX.Playing)
            windSFX.Play();

        ball = GetNode<Ball>("Ball");
        ball.IsStop = true;

        count = GetNode<Label>("CanvasLayer/Main/Panel/HBoxContainer/Number");
        count.Text = ball.Counter.ToString();

        camera = GetNode<Camera2D>("Ball/Camera2D");

        // camera.LimitRight = GetWindow().Size.X;
        camera.LimitBottom = GetWindow().Size.Y;

        Print("this is a limit " + camera.LimitBottom);

        readyCanvas = GetNode<CanvasLayer>("ReadyCanvas");

        readyShotLabel = readyCanvas.GetNode<RichTextLabel>("RichTextLabel");

        pauseCanvas = GetNode<CanvasLayer>("PauseCanvas");

        pause = pauseCanvas.GetNode<Pause>("Pause");
        pause.ResumeRequested += HandlePause;

        pauseBtn = GetNode<Button>("CanvasLayer/Main/HBoxContainer/Pause");
        pauseBtn.Pressed += HandlePause;

        resetBtn = GetNode<Button>("CanvasLayer/Main/HBoxContainer/Reset");
        resetBtn.Pressed += HandleReset;

        UpdateBallLabelPosition();
    }

    public override void _Input(InputEvent @event)
    {
        base._Input(@event);

        if (@event is InputEventKey keyEvent)
        {
            if (keyEvent.Pressed && !keyEvent.Echo)
            {
                if (keyEvent.Keycode == Key.Escape)
                {
                    Print("Escape pressed!");

                    HandlePause();
                }
            }
        }
    }

    private async void HandleReset()
    {
        try
        {
            var scene = GetTree().CurrentScene.SceneFilePath;

            // If you want to show the loading screen and fade:
            await SceneManager.ChangeScene(scene);
        }
        catch (System.Exception ex)
        {
            PrintErr($"Error: {ex.Message}\nCause: {ex.Source}");
            System.Environment.Exit(1);
        }
    }

    private void HandlePause()
    {
        Print("Clicked" + pauseCanvas.Visible);
        pauseCanvas.Visible = !pauseCanvas.Visible;
        GetTree().Paused = !GetTree().Paused;
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        count.Text = ball.Counter.ToString();

        UpdateBallLabelPosition();

        CheckWindSFX(delta);

        Print($"Audio {windSFX.GetPlaybackPosition()}\t{windSFX.VolumeDb}");
        Print($"Audio2 {windSFX2.GetPlaybackPosition()}\t{windSFX2.VolumeDb}");

        if (ball.IsStop)
        {
            if (!_windApplied)
            {
                _windApplied = true; // Lock it so it doesn't run again until reset

                //TODO:DEBUG

                var direction = (Settings.WindDirection)RandRange(0, 1);

                var flag = (Settings.WindStrength)RandRange(0, 2);

                var strength =
                    windStrengthLevel == Settings.WindStrength.Random
                        ? Settings.GetWindStrength(flag)
                        : Settings.GetWindStrength(windStrengthLevel);

                Settings.CurrentWindStrength = strength;
                Settings.CurrentWindDirection = Settings.GetWindDirection(direction);

                windLabel.Text =
                    windStrengthLevel == Settings.WindStrength.Random
                        ? windLabel.Text = Settings.GetWindStrengthText(flag)
                        : windLabel.Text = Settings.GetWindStrengthText(windStrengthLevel);

                windDirectionLabel.Text =
                    strength == 0 ? Settings.Cross
                    : direction == Settings.WindDirection.Left ? Settings.LeftArrow
                    : Settings.RightArrow;

                // windSFX.Attenuation = WindToAttenuation((float)strength);

                Print($" Attenuation {windSFX.Attenuation}");
            }
        }
        else
        {
            // Reset the flag when the ball is moving, so it can trigger again next time it stops
            _windApplied = false;
        }
    }

    private void OnWindFinished()
    {
        windSFX.Play();
    }

    private void CheckWindSFX(double delta)
    {
        /*  if (windSFX.Playing && windSFX.GetPlaybackPosition() >= 11.500f)
         {
             windSFX.Play(2.55f);
         }
         if (Settings.CurrentWindStrength <= 0)
         {
             windSFX.Seek(12.55f);
             windSFX.Playing = false;
             windSFX.Seek(0.00f);
         } */

        float dt = (float)delta;
        float target =
            Settings.CurrentWindStrength > 0
                ? Settings.CurrentWindStrength > 0.32f
                    ? 1.64f
                    : 0.56f
                : 0f;

        _master = Mathf.MoveToward(_master, target, dt / FadeTime);

        if (_master <= 0f)
        {
            windSFX.Stop();
            windSFX2.Stop();
            _cross = 1f;
            return;
        }

        if (!windSFX.Playing)
        {
            windSFX.Play(0f);
        }
        else if (_cross >= 1f && windSFX.GetPlaybackPosition() >= LoopEnd - CrossTime)
        {
            // Swap so windSFX is always the incoming player
            (windSFX, windSFX2) = (windSFX2, windSFX);
            windSFX.Play(LoopStart);
            _cross = 0f;
        }

        _cross = Mathf.MoveToward(_cross, 1f, dt / CrossTime);
        if (_cross >= 1f)
            windSFX2.Stop();

        // Equal-power curve avoids a volume dip mid-crossfade
        var linear = Mathf.Sin(_cross * Mathf.Pi / 2f) * _master;

        windSFX.VolumeDb = Mathf.LinearToDb(Mathf.Max(linear, 0.002f));
        windSFX2.VolumeDb = Mathf.LinearToDb(Mathf.Max(linear, 0.002f));
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        try
        {
            resetBtn.Pressed -= HandleReset;
            pauseBtn.Pressed -= HandlePause;
            windSFX.Finished -= OnWindFinished;

            QueueFree();
        }
        catch (System.Exception ex)
        {
            PrintErr($"Error: {ex.Message}\nCause: {ex.Source}");
            System.Environment.Exit(1);
        }
    }

    private void UpdateBallLabelPosition()
    {
        if (readyShotLabel is null || ball is null)
            return;

        readyCanvas.Visible = ball.IsStop;

        if (!ball.IsStop)
            return;

        Vector2 ballScreen = ball.GetGlobalTransformWithCanvas().Origin;
        Vector2 labelSize = readyShotLabel.Size;
        Vector2 offset = new(-labelSize.X * 0.5f, -labelSize.Y - 8.00f);

        readyShotLabel.GlobalPosition = ballScreen + offset;
    }
}
