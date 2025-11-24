namespace Calculator.Repositories.Interfaces
{
    public interface IMemoryRepository
    {
        double GetMemory();
        void MemoryClear();
        void MemoryAdd(double? value);
        void MemorySubtract(double? value);
    }
}
