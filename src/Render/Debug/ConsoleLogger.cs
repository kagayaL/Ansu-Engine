using System;

namespace Render.Debug;


//hеализация ILogger, которая выводит сообщения в стандартный поток консоли
public class ConsoleLogger : ILogger
{
    //dыводит информационное сообщение белым/стандартным цветом
    public void Info(string message)
    {
        Console.WriteLine($"[INFO] {message}");
    }

    
    //выводит предупреждение желтым цветом, чтобы привлечь внимание разработчика
    public void Warn(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"[WARN] {message}");
        Console.ResetColor();
    }

    
    //выводит ошибку красным цветом. Если передано исключение, выводит также его сообщение
    public void Error(string message, Exception? exception = null)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        if (exception != null)
        {
            Console.WriteLine($"[ERROR] {message} | Исключение: {exception.Message}");
        }
        else
        {
            Console.WriteLine($"[ERROR] {message}");
        }
        Console.ResetColor();
    }
}
