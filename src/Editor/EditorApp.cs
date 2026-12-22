using Core.Input;
using Core.Physics.Systems;
using Editor.Model;
using Editor.Panels;
using Editor.Serialization;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.ImGuiNet;
using Render.Camera;
using Render.Graphics;
using Render.Input;
using Runtime;

namespace Editor.App; 

// Game - готовая заготовка от MonoGame, позволяет
// открывать окно, рисовать кадры 60/с 
public class EditorApp : Game
{
    private GraphicsDeviceManager _graphics; // создает экран, следит за размером окна+переключение в полноэкр. режим
    private ImGuiRenderer _imgui = null!;
    
    private readonly EditorContext _context;
    private readonly EditorPanels _panels;
    private Renderer _renderer = null!;
    private ResourceManager _resourceManager = null!;
    private RenderSystem _renderSystem = null!;
    private Camera2d _camera2d = null!;
    private InputManager _inputManager = null!;
    private Render.Camera.Viewport _renderViewport = null!;

    public EditorApp(EditorContext context, EditorPanels panels)
    {
        _context = context;
        _panels = panels;
        _graphics = new GraphicsDeviceManager(this);  
        _graphics.PreferredBackBufferWidth = 1280;
        _graphics.PreferredBackBufferHeight = 720;
        
        IsMouseVisible = true;
        Window.Title = "Ansu-Engine";        
    }

    protected override void Initialize()
    {
        _imgui = new ImGuiRenderer(this);
        _imgui.RebuildFontAtlas();

        _renderer = new Renderer(GraphicsDevice);
        _resourceManager = new ResourceManager(GraphicsDevice);
        _context.ResourceManager = _resourceManager;
        _context.ComponentRegister = new ComponentRegister();
        _inputManager = new InputManager();

        _renderSystem = new RenderSystem(_renderer, _resourceManager);
        _camera2d = new Camera2d(1280, 720);
        _renderViewport = new Render.Camera.Viewport(_camera2d, 1280, 720); 
        _context.ViewPort.Camera = _camera2d;

        _context.LoadLevelAction = LoadLevel;

        _context.Document.Scene.World.AddSystem(new MovementSystem());
        _context.Document.Scene.World.AddSystem(new InputSystem(new GameInputProvider(_inputManager)));
        _context.Document.Scene.World.AddSystem(new PlayerMovementSystem());


        base.Initialize();
    }

    protected override void Update(GameTime gameTime)
    {
        if (_context.IsPlaying)
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            _context.Document.Scene.Update(deltaTime);
            _inputManager.Update();
        }

        base.Update(gameTime);
    }

    // метод, который MonoGame вызывает сам, чтобы нарисовать кадр (60/с)
    protected override void Draw(GameTime gameTime)
    {
        _imgui.BeforeLayout(gameTime); // ImGui готовится: обновляет ввод, начинает новый frame
        GraphicsDevice.Clear(new Color(35, 37, 42));

        // отрисовка сцены
        Rectangle bounds = _context.ViewPort.ScreenBounds;
        GraphicsDevice.ScissorRectangle = bounds;
        _renderer.Begin(_camera2d.GetViewMatrix());
        _renderSystem.DrawRenderList(_context.Document.Scene.World, _renderViewport);
        _renderer.End();
        GraphicsDevice.ScissorRectangle = GraphicsDevice.Viewport.Bounds;

        _panels.Draw(_context);        
        _imgui.AfterLayout(); //  ImGui завершает frame и выводит всё на экран
        base.Draw(gameTime);
    }

    // вызов LevelLoader
    public void LoadLevel(string path)
    {
        try
        {
            LevelLoader.LoadLevel(path, _context.Document.Scene.World, GraphicsDevice, _renderer, _resourceManager);
            _context.Status.Success("Level loaded");
        }
        catch (Exception exc)
        {
            _context.Status.Error($"Load failed: {exc.Message}");
        }
    }
}
