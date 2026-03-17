using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel.DataAnnotations;

/*
 * Так не правильно
 * 
var logger = new Logger();

logger.Log("Привет");

class SimpleLogService
{
    public void Write(string message) => Console.WriteLine(message);
}

class Logger
{
    SimpleLogService logService = new();
    public void Log(string message) => logService.Write($"{DateTime.Now} {message}");
}
*/




/*  Уже получше но не то надо в конструкторе копаться если что то менять надо
var logger = new Logger(new SimpleLogService());
logger.Log("Привет");

var logger2 = new Logger(new GreenLogService());
logger2.Log("Пока");

interface ILoggerService
{
    void Write(string message);
    
}

class SimpleLogService : ILoggerService
{
    public void Write(string message) => Console.WriteLine(message);
}


class GreenLogService : ILoggerService
{
    public void Write(string message)
    {
        var defaultColor = Console.ForegroundColor;
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine(message);
        Console.ForegroundColor = defaultColor;
    }
}

class Logger
{
    ILoggerService logger;

    public Logger(ILoggerService loggerService)
    {
        this.logger = loggerService;
    }
    public void Log(string message) => logger.Write(message);
   
}
*/


var service = new ServiceCollection()
    .AddTransient<ILogService, SimpleService>()
    .AddTransient<Logger>();

using var serviceProvider = service.BuildServiceProvider(); // получаем провайдер сервисов;

// 2 вариант
Logger? logger = serviceProvider.GetService<Logger?>();
logger.Log("dfdsf");
/* 1 вариант
ILogService? logService = serviceProvider.GetService<ILogService>(); // получаем сервис ILogService;

var logger = new Logger(logService);// создаем объект Logger;
logger.Log("Nissan"); // output: Nissan
*/


////////////////////// 2 задание /////////////////////////////////////////////////
Console.WriteLine("2 Задание\n");

var service2 = new ServiceCollection()
    .AddTransient<ITimeService, ShortTime>()
    .AddTransient<TimeMessage>();

var  serviceProvaider2 = service2.BuildServiceProvider();
var timeMessage = serviceProvaider2.GetService<TimeMessage>();//через конструктор
Console.WriteLine($"{timeMessage.GetTime()}");

//var time = serviceProvaider2.GetRequiredService<ITimeService>();
//Console.WriteLine($"{time?.GetTime()}");
/////////////////////////////////////////////////////////////////////////////////


Console.WriteLine("3 Задание");

var service3 = new ServiceCollection()
    .AddTransient<ICount, RandCount>();
//.AddSingleton<ICount, RandCount>(); при обращении получает всего 1 объект ICount
                                                //Counter1: 650427; Counter2: 650427
                                                //Counter1: 650427; Counter2: 650427
//.AddScoped<ICount, RandCount>(); т.к. мето вызывается 2 раза значит для 2 разных будет свой
//                                              Counter1: 620832; Counter2: 620832
//                                              Counter1: 816555; Counter2: 816555


using var serviceProvider2 = service3.BuildServiceProvider();

PrintOfWork3();
PrintOfWork3();

void PrintOfWork3()
{
    using IServiceScope scope = serviceProvider.CreateScope(); // контекст scope

    var randCount = serviceProvider2.GetService<ICount>();
    var randCount2 = serviceProvider2.GetService<ICount>();
    Console.WriteLine($"Counter1: {randCount.Value} Counter2: {randCount2.Value}");
}


    

public interface ICount
{
    int Value { get;  }
}

class RandCount:ICount
{
    ICount count;
    
    private int _value;
    Random random = new Random();
    public RandCount() => _value = random.Next(1,10000); 
    public int Value => _value;

    
        
    
}

////////////////////// 2 задание /////////////////////////////////////////////////
interface ITimeService
{
    public string GetTime();
}
class TimeMessage
{
    ITimeService timeService;

    public TimeMessage(ITimeService timeService) => this.timeService = timeService;
    public string GetTime() => $"Time: {timeService.GetTime()}";
}
class ShortTime :ITimeService
{
    public string GetTime() => DateTime.Now.ToShortTimeString();
}
/////////////////////////////////////////////////////////////////////


interface ILogService
{
    public void Write(string message);
}

class SimpleService:ILogService
{
    public void Write(string mess) => Console.WriteLine(mess);
}


class Logger
{
    ILogService? logService;
    public Logger(ILogService logService)
    {
        this.logService = logService;
    }
    public void Log(string message) => logService.Write($"{DateTime.Now} {message}");
}






