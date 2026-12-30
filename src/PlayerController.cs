namespace SquareUp;

using PurrNet.Cheetah;
using Godot;

public partial class PlayerController : SimulatedCharacterBody2D
{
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
    
    public float FallGravity => (2.0f * JumpHeight / (JumpTimeToDescent * JumpTimeToDescent)) * GravityScale;
    public float JumpGravity => (2.0f * JumpHeight / (JumpTimeToPeak * JumpTimeToPeak)) * GravityScale;
    public float JumpVelocity => (-2.0f * JumpHeight / JumpTimeToPeak) / GravityScale;

    private Vector2 _controlVelocity;
    private Vector2 _gravityVelocity;
    private bool _cancelCoyoteTime;
    private bool _previousIsJumping;
    private float _lastJumpRequestTime;
    private float _lastGroundedTime;
    private bool _jumped;

    [Simulate]
    void SimulateGravity()
    {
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
        if (IsOnWall())
        {
            _controlVelocity.X = 0;
        }
        
        var inputX = Input.GetAxis("move_left", "move_right");
        var speed = IsOnFloor() ? Speed : Speed * AirSpeed;
        var direction = new Vector2(inputX, 0);

        _controlVelocity = new Vector2(
            GetAxisControl(_controlVelocity.X, direction.X, speed, Match.DeltaTime),
            0
        );
    }

    [Simulate]
    void SimulateMovement()
    {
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
