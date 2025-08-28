using NoiseCLI.util;

PerlinNoise perlin = new PerlinNoise();
NoisePrinter printer = new NoisePrinter();


int w = Console.WindowWidth;
int h = Console.WindowHeight;
perlin.SetDimensions(w, h);

while(true)
{
    if(Console.WindowHeight != h || Console.WindowWidth != w)
    {
        w = Console.WindowWidth; 
        h = Console.WindowHeight;
        perlin.SetDimensions(w, h);
    }

    Noise2D noise = perlin.Step();
    printer.Print(noise);
    Thread.Sleep(10);
}