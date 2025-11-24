using Calculator.App.Extensions;
using Calculator.App.Models.RequestModels;
using Calculator.App.Models.ResponseModels;
using Calculator.Repositories.Enums;
using Calculator.Repositories.Interfaces;
using Calculator.Repositories.Models;
using Calculator.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Calculator.Controllers
{
    public class CalculatorController : Controller
    {
        private readonly IOptionsMonitor<CalculatorComponentModel>? _calculatorComponent;
        private readonly ICalculatorService? _calculatorService;
        private readonly IMemoryRepository? _memoryRepository;


        public CalculatorController(IOptionsMonitor<CalculatorComponentModel>? calculatorComponent,
            ICalculatorService? calculatorService,
            IMemoryRepository? memoryRepository)
        {
            _calculatorService = calculatorService;
            _calculatorComponent = calculatorComponent;
            _memoryRepository = memoryRepository;
        }

        [HttpGet]
        public IActionResult Index() => 
            View(_calculatorComponent?.CurrentValue?.ToViewModel());

        [HttpPost]
        public IActionResult Calculate([FromBody] CalculationRequestModel calculationRequestModel)
        {
            if (!ModelState.IsValid || calculationRequestModel == null)
                return BadRequest();

            var result = _calculatorService?.Calculate(calculationRequestModel.LeftOperand,
                calculationRequestModel.RightOperand,
                calculationRequestModel.Operation);

            return Json(new CalculationResponseModel(result ?? 0));
        }

        [HttpPost]
        public IActionResult Memory([FromBody] MemoryRequestModel? requestModel)
        {
            if (!ModelState.IsValid || requestModel == null)
                return BadRequest();

            switch (requestModel?.ButtonType)
            {
                case MemoryButtonType.MemoryClear:
                    _memoryRepository?.MemoryClear();
                    break;
                case MemoryButtonType.MemoryAdd:
                    _memoryRepository?.MemoryAdd(requestModel.Value);
                    break;
                case MemoryButtonType.MemorySubtract:
                    _memoryRepository?.MemorySubtract(requestModel.Value);
                    break;
                default:
                    break;
            }

            return Json(new MemoryResponseModel(_memoryRepository?.GetMemory()));
        }
    }
}
