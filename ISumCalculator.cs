using System.Runtime.InteropServices.JavaScript;

namespace HW3;

public interface ISumCalculator
{
    string Name { get; }
    public long Sum(long[] numbers);
}