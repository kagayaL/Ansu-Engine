/*using Xunit;

using Core.Math;
using Core.Physics.Components;
using Core.Scene.Serialization;
using System.Text.Json;

namespace Tests.Core;


public class ComponentSerializationTest
{
    [Fact]
    public void VelocitySerializationTest()
    {
        Velocity velocity = new Velocity(10, 10);
        SceneSerializer serializer = new ();
        ComponentData elem = serializer.SerializeComponent(velocity);

        Console.WriteLine($"start -- {elem.Data} ----- ");

        Velocity velocity1 = (Velocity)serializer.DeserializeComponent(elem)!;

        Assert.Equal(velocity, velocity1);

    }

}
*/