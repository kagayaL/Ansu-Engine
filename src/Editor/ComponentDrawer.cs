using Core.Attributes;
using Core.ECS;
using Core.Math;
using ImGuiNET;
using System.Reflection;

namespace Editor;
public class ComponentDrawer
{
    public static void DrawComponent<T>(ref T component) where T : IComponent
    {
        Type type = component.GetType();

        //проверка - скрытый ли это атрибут
        var hiddenAtr = type.GetCustomAttribute<HiddenAttribute>();
        if (hiddenAtr != null) return;

        var name = type.Name;
        //тут нужно вывести имя компонента!!!!
        ImGui.Text(name);
        object boxed = component;

        //проходим по всем публичным и не статичным свойствам компонента
        foreach (var prop in type.GetProperties(BindingFlags.Instance | BindingFlags.Public)) 
        {

            var value = prop.GetValue(boxed);
            DrawProperty(prop, ref value);
            prop.SetValue(boxed, value);

        }

        component = (T)boxed;
    }

    private static void DrawProperty(PropertyInfo? prop, ref object? value)
    {
        //имя свойства
        var name = prop!.Name;
        //тут вывести имя свойства !!!!!
        ImGui.Text(name);
        switch (value)
        {
            
                case int i:
                {
                    DrawInt(name, ref i);
                    value = i;
                    break;
                }
                case float f:
                {
                    var radianAtr = prop!.GetCustomAttribute<RadianAttribute>();
                    if (radianAtr != null) DrawRadianFloat(name, ref f);
                    else DrawFloat(name, ref f);
                    value = f;
                    break;
                }
                case bool b:
                {
                    DrawBool(name, ref b);
                    value = b;
                    break;
                }
                case Vector2 v:
                {
                    DrawVector2(name, ref v);
                    value = v;
                    break;
                }
                case string s:
                {
                    var pathAtr = prop!.GetCustomAttribute<PathAttribute>();
                    if (pathAtr != null) DrawPathString(name, ref s, pathAtr.Filter);
                    else DrawString(name, ref s);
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
    private static void DrawInt(string name, ref int value)
    {
        // числовое поле для ввода целых чисел
        ImGui.InputInt(name, ref value);
    }
    private static void DrawPathString(
        string name,
        ref string path,
        string filter)
        {
            // текстовое поле для указания пути к файлу 
            ImGui.InputText(name, ref path, 512);
        }

    private static void DrawString(string name, ref string text)
    {
        // текстовое поле для ввода и редактирования строк
        ImGui.InputText(name, ref text, 256);
    }

    private static void DrawRadianFloat(string name, ref float radian)
    {
        // здесь по идее нужно обращаться к методу который будет
        // радианы в градусы преобразовывать
    }

    private static void DrawFloat (string name, ref float value)
    {
        // ползунок для дробных чисел
        ImGui.DragFloat(name, ref value, 0.1f);
    }

    private static void DrawBool(string name, ref bool value)
    {
        // галочка включения/выключения параметра
        ImGui.Checkbox(name, ref value);
    }

    private static void DrawVector2(string name, ref Vector2 value)
    {
        var vector = new System.Numerics.Vector2(value.X, value.Y);

        // вызывает DragFloat2V, которая создает перетаскиваемый ползунок для 2D-вектора
        if (ImGui.DragFloat2(name, ref vector, 0.1f))
        {
            value = new Vector2(vector.X, vector.Y);
        }
    }
}
