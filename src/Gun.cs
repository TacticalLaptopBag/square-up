namespace SquareUp;

using Godot;
using PurrNet.Cheetah;

public partial class Gun : SimulatedIdentity2D
{
    [Export] public PackedScene BulletScene;

    private bool _previousIsShooting;
    private PlayerController _player;

    [On<Events.Spawned>]
    void Begin()
    {
        _player = GetParent<PlayerController>();
    }

    [Simulate]
    void SimulateControl()
    {
        var isShooting = Input.IsActionPressed("shoot");
        var justShot = !_previousIsShooting && isShooting;
        if (justShot)
        {
            var bullet = BulletScene.Instantiate<Bullet>();
            bullet.GlobalPosition = GlobalPosition;
            bullet.Direction = new Vector2(_player.FacingDirection, 0);
            GetTree().CurrentScene.AddChild(bullet);
        }

        _previousIsShooting = isShooting;
    }
}
