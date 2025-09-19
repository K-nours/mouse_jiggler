// See https://aka.ms/new-console-template for more information
using mouse_jiggler;
using System.Runtime.InteropServices;

[DllImport("user32.dll")]
static extern bool GetCursorPos(out POINT lpPoint);

[DllImport("user32.dll")]
static extern bool SetCursorPos(int X, int Y);

[DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint cButtons, uint dwExtraInfo);

uint MOUSEEVENTF_MOVE = 0x0001; // move mouse
//uint MOUSEEVENTF_LEFTDOWN = 0x0002; // press left button
//uint MOUSEEVENTF_LEFTUP = 0x0004; // release left button


POINT lastPosition;
GetCursorPos(out lastPosition);

PrintMouse();

var autoRestart = false;
var silent = false;

foreach (var arg in args)
{
    switch (arg)
    {
        case "-A":
        case "-auto":
            autoRestart = true;
            break;
        case "-s":
        case "-silent":
            silent = true;
            break;
        default:
            break;
    }
}

if (autoRestart)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("Auto restart activate, use CTRL+C to close the program");
    Console.ResetColor();
}

var keepMoving = true;
while (keepMoving)
{

    POINT currentPosition;
    GetCursorPos(out currentPosition);

    if (currentPosition.X == lastPosition.X && currentPosition.Y == lastPosition.Y)
    {
        SetCursorPos(5, 5);
        Random random = new Random();
        int newX = random.Next(-5, 15);
        int newY = random.Next(-5, 15);
        mouse_event(MOUSEEVENTF_MOVE, unchecked((uint)newX), unchecked((uint)newY), 0, 0);
        GetCursorPos(out currentPosition);
        if (!silent)
        {
            Console.WriteLine($"x:{currentPosition.X} y:{currentPosition.Y}");
        }
    }
    else if (!autoRestart)
    {
        // keepMoving = false;
        if (!silent)
        {
            Console.WriteLine($"{currentPosition.X} == {lastPosition.X} && {currentPosition.Y} == {lastPosition.Y}");
        }else
        {
            Console.Clear();
            PrintHappyMouse();
            PrintPause();
        }
              
            Console.WriteLine("Press any key to continue or 'Q' to quit: ");
        var key = Console.ReadKey();
        if (char.ToLower(key.KeyChar) == 'q')
        {
            keepMoving = false;
            Console.Clear();
        }
        else
        {
            Console.Clear();
            PrintMouse();
            PrintRestart();
        }        

    }
    else
    {
        Console.Clear();
        PrintWait();
        var wait = true;

        while (wait)
        {
            GetCursorPos(out currentPosition);
            Thread.Sleep(10000);
            if (currentPosition.X == lastPosition.X && currentPosition.Y == lastPosition.Y)
            {
                Console.Clear();
                PrintRestart();
                wait = false;
            }
            else
            {
                GetCursorPos(out lastPosition);
            }
        }

    }

    GetCursorPos(out currentPosition);
    lastPosition = currentPosition;
    var sleeRand = new Random().Next(1000, 3000);
    Thread.Sleep(sleeRand); // Check every second
}

Console.WriteLine("Program is closing...");

void PrintMouse()
{
    Console.WriteLine(" /\\_/\\");
    Console.WriteLine("( o.o )");
    Console.WriteLine(" > ^ <");
}

void PrintHappyMouse()
{
    Console.WriteLine(" /\\_/\\");
    Console.WriteLine("( ^.^ )");
    Console.WriteLine(" > ^ <");
}

void PrintRestart()
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Restarting...");
    Console.ResetColor();
}

void PrintWait()
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Wait to restart");
    Console.ResetColor();
}

void PrintPause()
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("Paused... Time for cheese");
    Console.ResetColor();
}