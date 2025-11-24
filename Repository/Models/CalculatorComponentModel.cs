using Calculator.Repositories.Enums;
using System.ComponentModel.DataAnnotations;

namespace Calculator.Repositories.Models
{
    public class CalculatorComponentModel
    {
        public static readonly string SectionName = "CalculatorComponent";

        [Required]
        public List<MemoryButton>? MemoryButtons { get; set; }

        [Required]
        public List<FunctionButton>? FunctionButtons { get; set; }

        [Required]
        public List<int>? NumericButtons { get; set; }

        [Required]
        public List<OperatorButton>? OperatorButtons { get; set; }
    }

    public abstract class ButtonBase
    {
        [Required]
        public string? Label { get; set; }
    }

    public class MemoryButton : ButtonBase
    {
        [Required]
        public MemoryButtonType? Type { get; set; }
    }

    public class FunctionButton : ButtonBase
    {
        [Required]
        public FunctionButtonType? Type { get; set; }
    }

    public class OperatorButton : ButtonBase
    {
        [Required]
        public OperatorButtonType? Type { get; set; }
    }
}
