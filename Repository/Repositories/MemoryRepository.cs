using Calculator.Repositories.Interfaces;

namespace Calculator.Repositories.Repositories
{
    public class MemoryRepository : IMemoryRepository
    {
        public double? _memoryStorage { get; private set; } = 0;

        public double GetMemory() => 
            _memoryStorage ?? 0;

        public void MemoryAdd(double? value) => 
            _memoryStorage += value;

        public void MemoryClear() => 
            _memoryStorage = 0;

        public void MemorySubtract(double? value) => 
            _memoryStorage -= value;
    }
}
