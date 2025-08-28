namespace NoiseCLI.util;

class Noise2D
{
    private double[,] noise;
    private int width;
    private int height;

    public double[,] Noise => noise;
    public int Width => width;
    public int Height => height;


    public Noise2D(double[,] noise)
    {
        this.noise = noise;
        this.width = noise.GetLength(0);
        this.height = noise.GetLength(1);
    }

    public double At(int x, int y)
    {
        return noise[x, y];
    }
}