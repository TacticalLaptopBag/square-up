namespace SquareUp;

using Godot;
using PurrNet.Cheetah;

public partial class Gun : SimulatedIdentity2D
{
    public bool Enabled;
    
    [Export] public PackedScene BulletScene;
    
    [Export] private int maxAmmo = 3;
    private int currentAmmo = 3;
    
    [Export] private float reloadDuration = 1.5f;
    private float reloadTimer = 0f;
    
    private bool _previousIsShooting;
    private PlayerController _player;

    [Signal]
    public delegate void ReloadedEventHandler();

    [Signal]
    public delegate void ShotEventHandler();
    
    [On<Events.Spawned>]
    void Begin()
    {
        _player = GetParent<PlayerController>();
    } 
    
    [On<GameStartedEvent>]
    void OnGameStarted(GameStartedEvent e)
    {
        Enabled = true;
    }

    [On<PlayerDiedEvent>]
    void OnPlayerDied()
    {
        Enabled = false;
    }

    [Simulate]
    void SimulateControl()
    {
        if(!Enabled) return;
        
        // Handle reload timer expiry - refill ammo when ready
        if (reloadTimer > 0f)
        {
            reloadTimer -= Match.DeltaTime;
            if (reloadTimer <= 0f)
            {
                reloadTimer = 0f;
                currentAmmo = maxAmmo;
                View(() => EmitSignal("Reloaded"));
            }
        }
        
        var isShooting = Input.IsActionPressed("shoot");
        var justShot = !_previousIsShooting && isShooting;
        
        if (justShot)
        {
            // Only fire if ammo > 0
            if (currentAmmo > 0)
            {
                var bullet = BulletScene.Instantiate<Bullet>();
                bullet.GlobalPosition = GlobalPosition;
                bullet.Direction = new Vector2(_player.FacingDirection, 0);
                GetTree().CurrentScene.AddChild(bullet);

                currentAmmo--;
                View(() => EmitSignal("Shot"));

                // Start reload timer
                reloadTimer = reloadDuration;
            }
        } 
        
        _previousIsShooting = isShooting;
    }
}
