using Editor.Serialization;
using Editor.Selection;
using Runtime;
namespace Editor.Model;

//объединение всех частей редактора
public sealed class EditorContext
{
    public EditorDocument Document { get; } // открытая сцена + состояние файла
    public SelectionService Selection { get; } // что выбрано
    public EditorActions Actions { get; } // что можно делать
    public EditorServices Services { get; } // файлы, лог и диалоги
    public EditorStatus Status { get; } // короткое сообщение внизу
    public ViewportState ViewPort { get; } // размер вьюпорта и камера
    public ResourceManager ResourceManager { get; set; } = null!;
    public ComponentRegister ComponentRegister { get; set; } = null!;
    public Action<string>? LoadLevelAction { get; set; }
    public bool IsPlaying { get; set; } = false; // свойство, которое хранит состояние редактора

    public EditorContext(
        EditorDocument document,
        SelectionService selection,
        EditorActions actions,
        EditorServices services,
        EditorStatus status,
        ViewportState viewport)
    {
        Document = document;
        Selection = selection;
        Actions = actions;
        Services = services;
        Status = status;
        ViewPort = viewport;
    }
}