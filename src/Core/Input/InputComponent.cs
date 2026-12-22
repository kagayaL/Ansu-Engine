using Core.ECS;
using Core.Math;

namespace Core.Input;

public struct InputComponent : IComponent
{
    public Vector2 Direction { get; set; }
    public float Speed { get; set; }

    public InputComponent(float speed = 200f)
    {
        Direction = Vector2.Zero;

        Speed = speed;
    }

}