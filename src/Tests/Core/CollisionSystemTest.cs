using Xunit;

using Core.ECS;
using Core.Events;
using Core.Math;
using Core.Physics;
using Core.Physics.Components;
using Core.Physics.Systems;

namespace Tests.Core;

public class CollisionSystemTest
{
    [Fact]
    public void FallingBodyStopsOnPlatform()
    {
        EventBus eventBus = new EventBus();
        World world = new World(eventBus);
        world.AddSystem(new MovementSystem());
        world.AddSystem(new CollisionSystem(eventBus));

        List<CollisionEvent> collisions = new List<CollisionEvent>();
        eventBus.Subscribe<CollisionEvent>(collisions.Add);

        Rect bounds = new Rect(0, 0, 10, 10);
        Entity body = world.CreateEntity();
        world.AddComponent(body, new Transform(0, 0));
        world.AddComponent(body, new Collider(bounds));
        world.AddComponent(body, new Velocity(0, 4));

        Entity platform = world.CreateEntity();
        world.AddComponent(platform, new Transform(0, 12));
        world.AddComponent(platform, new Collider(bounds));

        world.Update(0);
        Assert.Empty(collisions);

        // За секунду тело доходит до платформы и останавливается на её верхней границе.
        world.Update(1);

        Assert.Equal(2, collisions.Count);
        Assert.Contains(new CollisionEvent(body, Side.Bottom, platform), collisions);
        Assert.Contains(new CollisionEvent(platform, Side.Top, body), collisions);
        Assert.Equal(2f, world.GetComponent<Transform>(body).Position.Y);
        Assert.Equal(0f, world.GetComponent<Velocity>(body).Direction.Y);
    }

    [Fact]
    public void FallingBodyKeepsMovingThroughTrigger()
    {
        EventBus eventBus = new EventBus();
        World world = new World(eventBus);
        world.AddSystem(new MovementSystem());
        world.AddSystem(new CollisionSystem(eventBus));

        List<CollisionEvent> collisions = new List<CollisionEvent>();
        eventBus.Subscribe<CollisionEvent>(collisions.Add);

        Rect bounds = new Rect(0, 0, 10, 10);
        Entity body = world.CreateEntity();
        world.AddComponent(body, new Transform(0, 0));
        world.AddComponent(body, new Collider(bounds));
        world.AddComponent(body, new Velocity(0, 4));

        Entity trigger = world.CreateEntity();
        world.AddComponent(trigger, new Transform(0, 12));
        world.AddComponent(trigger, new Collider(bounds) { IsTrigger = true });

        // Тело входит в триггер и продолжает двигаться с той же скоростью.
        world.Update(1);

        Assert.Equal(2, collisions.Count);
        Assert.Contains(new CollisionEvent(body, Side.Bottom, trigger) { IsTrigger = true }, collisions);
        Assert.Contains(new CollisionEvent(trigger, Side.Top, body) { IsTrigger = true }, collisions);
        Assert.Equal(4f, world.GetComponent<Transform>(body).Position.Y);
        Assert.Equal(4f, world.GetComponent<Velocity>(body).Direction.Y);
    }
}
