namespace SquareUp;

using PurrNet.Cheetah;
using Godot;

public struct PlayerDiedEvent : IEvent
{
    public PlayerID PlayerId;
}

public partial class PlayerController : SimulatedCharacterBody2D
{
    public bool Enabled;

    [Export] public int MaxHealth;
    
    [Export] public Node2D[] FlipSprites;
    [Export] public Node2D[] FlipNodes;
    
    [Export] public float Speed;
    [Export] public float AirSpeed;
    [Export] public float Acceleration;
    [Export] public float Deceleration;

    [Export] public bool JumpEnabled = true;
    [Export] public bool AlwaysFullJump;
    [Export] public float GravityScale = 1f;
    [Export] public float JumpHeight;
    [Export] public float JumpTimeToPeak;
    [Export] public float JumpTimeToDescent;
    [Export] public float JumpCancelMultiplier = 2f;

    [Export] public float JumpBuffer;
    [Export] public float CoyoteTime;

    public int Health;
    public bool Dead;

    public int FacingDirection = 1;
    
    public float FallGravity => (2.0f * JumpHeight / (JumpTimeToDescent * JumpTimeToDescent)) * GravityScale;
    public float JumpGravity => (2.0f * JumpHeight / (JumpTimeToPeak * JumpTimeToPeak)) * GravityScale;
    public float JumpVelocity => (-2.0f * JumpHeight / JumpTimeToPeak) / GravityScale;

    private Vector2 _controlVelocity;
    private Vector2 _gravityVelocity;
    private bool _cancelCoyoteTime;
    private int _previousFacingDirection = 1;
    private bool _previousIsJumping;
    private bool _previousIsOnWall;
    private float _lastJumpRequestTime;
    private float _lastGroundedTime;
    private bool _jumped;
    public int InputDirection = 1;

    [Signal]
    public delegate void PlayerDiedEventHandler(PlayerController player);

    [On<Events.Spawned>]
    void Begin()
    {
        Health = MaxHealth;
    }

    [On<PlayerDiedEvent>]
    void OnPlayerDied(PlayerDiedEvent e)
    {
        if (e.PlayerId == OwnerId)
        {
            View(() =>
            {
                GD.Print("D'OH!");
                EmitSignalPlayerDied(this);
            });
            
            QueueFree();
        }
        else
        {
            Enabled = false;
        }
    }

    [On<GameStartedEvent>]
    void OnGameStarted(GameStartedEvent e)
    {
        Enabled = true;
    }

    [Simulate]
    void SimulateGravity()
    {
        if (!Enabled) return;
        
        if (_gravityVelocity.Y > 0 && IsOnFloor())
        {
            _gravityVelocity = Vector2.Zero;
            return;
        }

        if (IsOnCeiling())
        {
            _gravityVelocity.Y = 0;
        }
        
        var isJumping = Input.IsActionPressed("jump");
        var justJumped = !_previousIsJumping && isJumping;
        if (justJumped)
        {
            TryJump();
        } else if (isJumping && Match.Time - _lastJumpRequestTime <= JumpBuffer)
        {
            TryJump();
        }
        
        float gravityForce;
        if (_gravityVelocity.Y < 0)
        {
            gravityForce = AlwaysFullJump || isJumping
                ? JumpGravity
                : FallGravity * JumpCancelMultiplier;
        }
        else
        {
            gravityForce = FallGravity;
        }

        gravityForce *= Match.DeltaTime;

        _gravityVelocity.Y += gravityForce;
        _previousIsJumping = isJumping;
    }
    
    [Simulate]
    void SimulateControl()
    {
        if (!Enabled) return;
        
        var justHitWall = !_previousIsOnWall && IsOnWall();
        if (justHitWall)
        {
            _controlVelocity.X = 0;
            InputDirection *= -1;
        }

        var inputX = Input.GetActionStrength("move") * InputDirection;
        var speed = IsOnFloor() ? Speed : Speed * AirSpeed;
        var direction = new Vector2(inputX, 0);

        _controlVelocity = new Vector2(
            GetAxisControl(_controlVelocity.X, direction.X, speed, Match.DeltaTime),
            0
        );

        _previousIsOnWall = IsOnWall();
        
        if (InputDirection > 0)
        {
            FacingDirection = 1;
        } else if (InputDirection < 0)
        {
            FacingDirection = -1;
        }
        if (_previousFacingDirection != FacingDirection)
        {
            FlipCharacter();
        }

        _previousFacingDirection = FacingDirection;
    }

    public void FlipCharacter()
    {
        View(() => {
            // Flip sprites
            foreach (var node in FlipSprites)
            {
                node.Set("flip_h", FacingDirection < 0);
            }
        });
            
        // Flip position
        foreach (var node in FlipNodes)
        {
            var flippedPos = node.Position;
            flippedPos.X *= -1;
            node.Position = flippedPos;
        }
    }

    [Simulate]
    void SimulateMovement()
    {
        if (!Enabled) return;
        
        Velocity = _controlVelocity + _gravityVelocity;
        MoveAndSlide();
        if (IsOnFloor())
        {
            _lastGroundedTime = Match.Time;
            if (_jumped)
            {
                _jumped = false;
            }
        }
    }

    [Command]
    public void TakeDamage([Sender] PlayerID sender = default)
    {
        View(() => GD.Print("owchie :("));
        Health -= 1;

        if (!Dead && Health <= 0)
        {
            Dead = true;
            var diedEvent = new PlayerDiedEvent
            {
                PlayerId = OwnerId,
            };
            Match.Send(diedEvent);
        }
    }
    
    private void TryJump()
    {
        _lastJumpRequestTime = Match.Time;
        if (!IsOnFloor() && (_jumped || Match.Time - _lastGroundedTime > CoyoteTime))
        {
            return;
        }

        _gravityVelocity.Y = JumpVelocity;
        _jumped = true;
    }

    private float GetAxisControl(float currentVelocity, float direction, float speed, float delta)
    {
        if (Mathf.IsZeroApprox(direction))
        {
            return Deceleration > 0
                ? Mathf.MoveToward(currentVelocity, 0, speed * Deceleration * delta)
                : 0;
        }

        var isDesiredDirectionInverted = direction * currentVelocity < 0.0f;
        var acceleration = isDesiredDirectionInverted ? Deceleration : Acceleration;

        var desiredVelocity = direction * speed;
        return acceleration > 0
            ? Mathf.MoveToward(currentVelocity, desiredVelocity, speed * acceleration * delta)
            : desiredVelocity;
    }
}
