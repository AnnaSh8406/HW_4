 

namespace HW3;

public class PlinqSumCalculator : ISumCalculator
{
    public string Name { get; }

    public PlinqSumCalculator(string name)
    {
        Name = name;
    }
    public long Sum(long[] numbers)
    {
        return numbers.AsParallel().Sum();
    }
}