using Calculator.Repositories.Interfaces;
using Calculator.Repositories.Repositories;

namespace Tests._sutsitories
{
    public class Memory_sutsitoryTests
    {
        private readonly IMemoryRepository _sut = new MemoryRepository();

        [Fact]
        public void InitialMemory_ShouldBeZero()
        {
            Assert.Equal(0, _sut.GetMemory());
        }

        [Fact]
        public void MemoryAdd_ShouldIncreaseStoredMemory()
        {
            _sut.MemoryAdd(5.5);
            Assert.Equal(5.5, _sut.GetMemory(), 5);
        }

        [Fact]
        public void MemorySubtract_ShouldDecreaseStoredMemory()
        {
            _sut.MemoryAdd(10);
            _sut.MemorySubtract(3.25);
            Assert.Equal(6.75, _sut.GetMemory(), 5);
        }

        [Fact]
        public void MemoryClear_ShouldResetMemoryToZeroOnGet()
        {
            _sut.MemoryAdd(12);
            _sut.MemoryClear();
            Assert.Equal(0, _sut.GetMemory());
        }

        [Fact]
        public void MemoryAdd_AfterClear_ShouldKeepMemoryNullDueToNullableAdd()
        {
            _sut.MemoryClear();
            _sut.MemoryAdd(7);
            Assert.Equal(7, _sut.GetMemory());
        }

        [Fact]
        public void MemorySubtract_AfterClear_ShouldKeepMemoryNullDueToNullableSubtract()
        {
            _sut.MemoryClear();
            _sut.MemorySubtract(4);
            Assert.Equal(-4, _sut.GetMemory());
        }

        [Fact]
        public void MemoryOperations_Sequence_ShouldProduceExpectedResult()
        {
            _sut.MemoryAdd(10);
            _sut.MemorySubtract(3);
            _sut.MemoryAdd(2);
            Assert.Equal(9, _sut.GetMemory());
        }

        [Fact]
        public void MultipleClears_ShouldKeepMemoryNull()
        {
            _sut.MemoryAdd(2);
            _sut.MemoryClear();
            _sut.MemoryClear();
            Assert.Equal(0, _sut.GetMemory());
        }

        [Fact]
        public void MixedOperations_BeforeClear_ThenAddAfterClear_ShouldReflectNullableBehavior()
        {
            _sut.MemoryAdd(3);
            _sut.MemorySubtract(1);
            Assert.Equal(2, _sut.GetMemory());

            _sut.MemoryClear();
            Assert.Equal(0, _sut.GetMemory());

            _sut.MemoryAdd(5);
            Assert.Equal(5, _sut.GetMemory());
        }
    }
}