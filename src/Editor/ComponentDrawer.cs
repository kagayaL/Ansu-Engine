

using Core.Attributes;
using Core.ECS;
using Core.Math;
using System.Reflection;

namespace Editor;
public class ComponentDrawer
{
    public void DrawComponent(IComponent component)
    {
        Type type = component.GetType();

        //проверка - скрытый ли это атрибут
        var hiddenAtr = type.GetCustomAttribute<HiddenAttribute>();
        if (hiddenAtr != null) return;

        var name = type.Name;
        //тут нужно вывести имя компонента!!!!

        //проходим по всем публичным и не статичным свойствам компонента
        foreach (var prop in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)) 
        {

            var value = prop.GetValue(component);
            DrawProperty(prop, ref value);
            prop.SetValue(component, value);

        }
    }

    private void DrawProperty(PropertyInfo? prop, ref object? value)
    {
        //имя свойства
        var name = prop!.Name;
        //тут вывести имя свойства !!!!!
        switch (value)
        {
                case int i:
                {
                    DrawInt(ref i);
                    value = i;
                    break;
                }
                case float f:
                {
                    var radianAtr = prop!.GetCustomAttribute<RadianAttribute>();
                    if (radianAtr != null) DrawRadianFloat(ref f);
                    else DrawFloat(ref f);
                    value = f;
                    break;
                }
                case bool b:
                {
                    DrawBool(ref b);
                    value = b;
                    break;
                }
                case Vector2 v:
                {
                    DrawVector2(ref v);
                    value = v;
                    break;
                }
                case string s:
                {
                    var pathAtr = prop!.GetCustomAttribute<PathAttribute>();
                    if (pathAtr != null) DrawPathString(ref s, pathAtr.Filter);
                    else DrawString(ref s);
                    value = s;
                    break;
                }
                default:
                //какую то ошибку мб выводить, пока в консоль хз как там поток ошибок сделать
                Console.WriteLine($"Свойство {name} имеет неизвестный тип");
                break;
        }
    }
    
    //Тут нужно написать реализацию для каждого типа
    private void DrawInt(ref int value)
    {

    }
    private void DrawPathString(ref string path, string filter)
    {

    }
    private void DrawString(ref string text)
    {

    }

    private void DrawRadianFloat(ref float radian) 
    { 

    }

    private void DrawFloat (ref float value)
    {

    }

    private void DrawBool(ref bool value)
    {

    }

    private void DrawVector2(ref Vector2 value)
    {

    }
}

