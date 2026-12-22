namespace Core.Physics.Systems;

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
        var entities = world.Query<Transform, Collider>().ToList();
        var collisions = new List<CollisionEvent>();

        for (int i = 0; i < entities.Count; i++)
        {
            Entity e1 = entities[i];
            ref var transform1 = ref world.GetComponent<Transform>(e1);
            var collider1 = world.GetComponent<Collider>(e1);

            for (int j = i + 1; j < entities.Count; j++)
            {
                Entity e2 = entities[j];
                var collider2 = world.GetComponent<Collider>(e2);
                Rect bounds1 = collider1.GetWorldBounds(transform1.Position);
                Rect bounds2 = collider2.GetWorldBounds(world.GetComponent<Transform>(e2).Position);

                if (bounds1.Intersects(bounds2))
                {
                    ResolveCollision(world, collisions, e1, bounds1, collider1, e2, bounds2, collider2);
                }
            }
        }

        // Подписчики могут удалять сущности или компоненты при обработке событий.
        foreach (var collision in collisions)
        {
            _eventBus.Publish(collision);
        }
    }

    private static void ResolveCollision(World world, List<CollisionEvent> collisions,
        Entity e1, Rect bounds1, Collider collider1,
        Entity e2, Rect bounds2, Collider collider2)
    {
        // Расстояние между противоположными границами учитывает и полное вложение.
        float left = bounds1.Right - bounds2.Left;
        float right = bounds2.Right - bounds1.Left;
        float up = bounds1.Bottom - bounds2.Top;
        float down = bounds2.Bottom - bounds1.Top;
        bool moveLeft = left < right;
        bool moveUp = up < down;
        float horizontalDistance = moveLeft ? left : right;
        float verticalDistance = moveUp ? up : down;

        Vector2 separation;
        Side side1;
        Side side2;
        if (horizontalDistance < verticalDistance)
        {
            separation = new Vector2(moveLeft ? -horizontalDistance : horizontalDistance, 0f);
            side1 = moveLeft ? Side.Right : Side.Left;
            side2 = moveLeft ? Side.Left : Side.Right;
        }
        else
        {
            separation = new Vector2(0f, moveUp ? -verticalDistance : verticalDistance);
            side1 = moveUp ? Side.Bottom : Side.Top;
            side2 = moveUp ? Side.Top : Side.Bottom;
        }

        bool isTrigger = collider1.IsTrigger || collider2.IsTrigger;
        if (!isTrigger)
        {
            // Односторонняя платформа блокирует тело при контакте сверху.
            if ((collider2.IsOneWay && side1 != Side.Bottom) ||
                (collider1.IsOneWay && side2 != Side.Bottom))
            {
                return;
            }

            SeparateBodies(world, e1, e2, separation);
        }

        collisions.Add(new CollisionEvent(e1, side1, e2) { IsTrigger = isTrigger });
        collisions.Add(new CollisionEvent(e2, side2, e1) { IsTrigger = isTrigger });
    }

    private static void SeparateBodies(World world, Entity first, Entity second, Vector2 separation)
    {
        // MovementSystem перемещает только сущности с Velocity.
        bool firstMoves = world.HasComponent<Velocity>(first);
        bool secondMoves = world.HasComponent<Velocity>(second);
        float share = firstMoves && secondMoves ? 0.5f : 1f;

        if (firstMoves)
        {
            MoveOutOfContact(world, first, separation * share);
        }

        if (secondMoves)
        {
            MoveOutOfContact(world, second, separation * -share);
        }
    }

    private static void MoveOutOfContact(World world, Entity entity, Vector2 separation)
    {
        ref var transform = ref world.GetComponent<Transform>(entity);
        transform.Position += separation;

        ref var velocity = ref world.GetComponent<Velocity>(entity);
        Vector2 direction = velocity.Direction;
        velocity.Direction = new Vector2(
            direction.X * separation.X < 0f ? 0f : direction.X,
            direction.Y * separation.Y < 0f ? 0f : direction.Y);
    }
}
