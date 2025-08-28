using System;
using System.Text;
namespace NoiseCLI.util;

class NoisePrinter
{
    private static readonly char[] Ramp = ".,:;-~+=*#%@".ToCharArray();

    public NoisePrinter() 
    {
        ConsoleSetup();
        SyncBuffersizeToWindow();
    }

    private void ConsoleSetup()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false;
    }

    private void SyncBuffersizeToWindow()
    {
        try
        {
            Console.SetBufferSize(Console.WindowWidth, Console.WindowHeight);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Warning: Could not set console buffer size to match window size.");
            // Ignore if the buffer size cannot be set (e.g., when the window is too small)
        }
    }

    public void Print(Noise2D noise)
    {
        int h = Math.Min(noise.Height, Console.BufferHeight);
        int w = Math.Min(noise.Width, Console.BufferWidth);

        Console.SetCursorPosition(0, 0);

        // Reuse a line buffer so we always write exactly w chars (prevents leftovers/wrap)
        var line = new char[w];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                double v = noise.At(x, y); // 0..1
                double g = v; // optional contrast tweak: g = Math.Pow(v, 0.9);
                int idx = (int)Math.Round(g * (Ramp.Length - 1));
                if (idx < 0) idx = 0; else if (idx >= Ramp.Length) idx = Ramp.Length - 1;

                line[x] = Ramp[idx];
            }
            Console.Write(line);
            if (y < h - 1) Console.Write('\n'); // next row
        }

        // If console is taller than our noise, blank the remaining rows once
        for (int y = h; y < Console.BufferHeight; y++)
        {
            Console.Write(new string(' ', w));
            if (y < Console.BufferHeight - 1) Console.Write('\n');
        }
    }
}