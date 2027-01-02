namespace SquareUp;

using Godot;
using PurrNet.Cheetah;

public partial class Bullet : SimulatedArea2D
{
    [Export] public float Speed = 600f;
    [Export] public float ExpireTime = 5f;
    public Vector2 Direction;
    public float Age;

    [Simulate]
    void SimulateFly()
    {
        Position += Direction * Speed * Match.DeltaTime;
        Age += Match.DeltaTime;
        if (Age >= ExpireTime)
        {
            QueueFree();
        }
    }

    [On<Events.Touched2D>]
    void Touched(Events.Touched2D touched)
    {
        if (touched.Other is PlayerController player)
        {
            View(() => GD.Print("Collided with player!"));
            player.TakeDamage();
        }

        QueueFree();
    }
}
