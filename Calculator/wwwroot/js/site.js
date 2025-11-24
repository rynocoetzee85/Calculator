const display = document.getElementById('calc-display');
const memory = document.getElementById('calc-memory');

function onMemoryButtonClick(buttonType) {
    fetch(`/Calculator/Memory`, {
        method: 'POST',
        headers: {
            "Content-Type": 'application/json'
        },
        body: JSON.stringify({
            buttonType: buttonType,
            value: display.value
        }),
    })
    .then(response => response.json())
    .then(resp => {
        if (buttonType == 'MemoryRecall') {
            display.value = resp.value;
        } else {
            memory.value = resp.value;
        }
    })
    .catch(error => {
        console.error('Error:', error);
    });
}

function onNumericButtonClick(value) {
    if (display.value == '0') {
        display.value = value
    } else {
        display.value += value
    }
}

function onFunctionButtonClick(func) {
    switch (func) {
        case 'ClearEntry':
            display.value = '';
            break;
        case 'ClearAll':
            display.value = '';
            leftOperand = 0;
            updateCalculationStep('', '', '', '', '');
            break;
        case 'BackSpace':
            display.value = display.value.slice(0, -1);
            break;
    }
}

const equalsOp = 'Equals';

let leftOperand = 0;
let currentOperator = null;

let lastOperator = null;
let lastRightOperand = null;

function onOperatorButtonClick(operator) {
    const displayValue = Number.parseFloat(display.value);

    if (operator === equalsOp && currentOperator == null && lastOperator != null) {
        performCalculation(leftOperand, lastRightOperand, lastOperator);
        return;
    }

    if (currentOperator == null && operator !== equalsOp) {
        leftOperand = displayValue;
        currentOperator = operator;
        display.value = '0';
        updateCalculationStep(leftOperand, '[Waiting for input]', operator, '[Undetermined]');
        return;
    }

    if (displayValue === 0 && operator !== equalsOp) {
        currentOperator = operator;
        updateCalculationStep(leftOperand, '[Waiting for input]', operator, '[Undetermined]');
        return;
    }

    performCalculation(leftOperand, displayValue, currentOperator, operator);
}

function performCalculation(left, right, op, nextOperator = null) {
    fetch(`/Calculator/Calculate`, {
        method: 'POST',
        headers: {
            "Content-Type": 'application/json'
        },
        body: JSON.stringify({
            leftOperand: left,
            rightOperand: right,
            operation: op
        })
    })
    .then(res => res.json())
    .then(resp => {
        display.value = resp.calculationResult;
        leftOperand = resp.calculationResult;

        lastOperator = op;
        lastRightOperand = right;

        if (nextOperator && nextOperator !== equalsOp) {
            currentOperator = nextOperator;
            display.value = '0';
        } else {
            currentOperator = null;
        }

        updateCalculationStep(left, right, op, resp.calculationResult);
    })
    .catch(err => console.error('Error:', err));
}

function updateCalculationStep(left, right, operation, result, equalsLabel = '=') {
    const stepContainer = document.getElementById('calculation-step');
    stepContainer.innerText = `${left} ${operation} ${right} ${equalsLabel} ${result}`;
}