
namespace Core.Physics.Systems;

using System;
using System.Collections.Generic;

using Core.ECS;
using Core.Events;
using Core.Math;
using Core.Physics.Components;

public class CollisionSystem : ISystem
{
    private readonly EventBus _eventBus;

    public CollisionSystem(EventBus eventBus)
    {
        _eventBus = eventBus;
    }

    public void Update(World world, float deltaTime)
    {
        var entities = new List<Entity>();

        foreach (var entity in world.Query<Transform, Collider>())
        {
            entities.Add(entity);
        }

        for (int i = 0; i < entities.Count; i++)
        {
            Entity e1 = entities[i];

            for (int j = i + 1; j < entities.Count; j++)
            {
                Entity e2 = entities[j];

                ResolveCollision(world, e1, e2);
            }
        }
    }

    private void ResolveCollision(World world, Entity e1, Entity e2)
    {
        ref var transform1 = ref world.GetComponent<Transform>(e1);
        ref var collider1 = ref world.GetComponent<Collider>(e1);

        ref var transform2 = ref world.GetComponent<Transform>(e2);
        ref var collider2 = ref world.GetComponent<Collider>(e2);

        Rect bounds1 = collider1.GetWorldBounds(transform1.Position);
        Rect bounds2 = collider2.GetWorldBounds(transform2.Position);

        if (!bounds1.Intersects(bounds2))
        {
            return;
        }

        Rect overlap = bounds1.Overlap(bounds2);

        Side side1;
        Side side2;

        bool horizontal;
        float direction;
        float penetration;

        if (overlap.Width < overlap.Height)
        {
            horizontal = true;
            penetration = overlap.Width;

            if (bounds1.X < bounds2.X)
            {
                side1 = Side.Right;
                side2 = Side.Left;
                direction = 1f;
            }
            else
            {
                side1 = Side.Left;
                side2 = Side.Right;
                direction = -1f;
            }
        }
        else
        {
            horizontal = false;
            penetration = overlap.Height;

            if (bounds1.Y < bounds2.Y)
            {
                side1 = Side.Bottom;
                side2 = Side.Top;
                direction = 1f;
            }
            else
            {
                side1 = Side.Top;
                side2 = Side.Bottom;
                direction = -1f;
            }
        }

        if (collider2.IsOneWay && side1 != Side.Bottom)
        {
            return;
        }

        if (collider1.IsOneWay && side2 != Side.Bottom)
        {
            return;
        }

        Velocity? velocity1 = world.GetComponent<Velocity>(e1);
        Velocity? velocity2 = world.GetComponent<Velocity>(e2);

        float speed1 = horizontal? velocity1?.Direction.X ?? 0f: velocity1?.Direction.Y ?? 0f;

        float speed2 = horizontal? velocity2?.Direction.X ?? 0f: velocity2?.Direction.Y ?? 0f;

        float weight1 = MathF.Abs(speed1);
        float weight2 = MathF.Abs(speed2);

        float totalWeight = weight1 + weight2;

        float share1;
        float share2;

        if (totalWeight < 0.0001f)
        {
            share1 = 0.5f;
            share2 = 0.5f;
        }
        else
        {
            share1 = weight1 / totalWeight;
            share2 = weight2 / totalWeight;
        }

        float move1 = penetration * share1;
        float move2 = penetration * share2;

        if (horizontal)
        {
            transform1.Position += new Vector2(-direction * move1, 0f);
            transform2.Position += new Vector2(direction * move2, 0f);
        }
        else
        {
            transform1.Position += new Vector2(0f, -direction * move1);
            transform2.Position += new Vector2(0f, direction * move2);
        }

        float closingSpeed = (speed1 - speed2) * direction;

        if (closingSpeed > 0f)
        {

            if (velocity1.HasValue)
            {
                StopVelocity(world, e1, horizontal);
            }

            if (velocity2.HasValue)
            {
                StopVelocity(world, e2, horizontal);
            }
        }

        _eventBus.Publish(new CollisionEvent(e1, side1, e2));
        _eventBus.Publish(new CollisionEvent(e2, side2, e1));
    }

    private void StopVelocity(World world, Entity entity, bool horizontal)
    {
        ref var velocity = ref world.GetComponent<Velocity>(entity);

        Vector2 direction = velocity.Direction;

        if (horizontal)
        {
            velocity.Direction = new Vector2(0f, direction.Y);
        }
        else
        {
            velocity.Direction = new Vector2(direction.X, 0f);
        }
    }
}
