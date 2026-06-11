using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Globalization;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private decimal resultValue = 0;
        private string lastOperation = "";
        private bool newNumber = true;
        private bool isDegreeMode = true;
        private bool equalsPressed = false;
        private decimal memoryValue = 0;
        private decimal lastInput = 0;

        private string lastFullOperation = "";
        private decimal lastSecondOperand = 0; 
        private string currentExpression = "";
        private string firstOperandBeforeOperation = "";
        private bool operationClicked = false;

        public MainWindow()
        {
            InitializeComponent();
            UpdateButtonStates();
        }

private bool decimalPointEntered = false;

private void Button_Click(object sender, RoutedEventArgs e)
{
    string number = (sender as Button).Content.ToString();

    if (number == "." && txtResult.Text.Contains("."))
    {
        return; 
    }

    if (newNumber)
    {
        txtResult.Text = number;
        newNumber = false;
        equalsPressed = false;

        if (number == ".")
        {
            txtResult.Text = "0.";
        }
    }
    else
    {
        txtResult.Text += number;
    }

    if (decimal.TryParse(txtResult.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedValue))
    {
        lastInput = parsedValue;
        UpdateExpressionText();
    }
    else
    {
        txtResult.Text = "Invalid Input";
        newNumber = true;
        equalsPressed = false;
        return;
    }
}


           

        private void Operation_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string operation = button.Content.ToString();

            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (!decimal.TryParse(txtResult.Text, out decimal currentValue))
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                    return;
                }

                if (!operationClicked && !newNumber)
                {
                    Equals();
                }

                resultValue = currentValue;
                lastOperation = operation;
                firstOperandBeforeOperation = txtResult.Text;  
                currentExpression = $"{firstOperandBeforeOperation} {lastOperation}"; 

                newNumber = true;
                equalsPressed = false;
                operationClicked = true; 
                UpdateExpressionText();
            }
        }

        private void Equals_Click(object sender, RoutedEventArgs e)
{
    Equals();
}


private void Equals()
{
    if (string.IsNullOrEmpty(txtResult.Text))
    {
        txtResult.Text = "Error: No input";
        ResetCalculatorState();
        return;
    }

    if (string.IsNullOrEmpty(lastOperation))
    {
        if (equalsPressed)
        {
            if (!string.IsNullOrEmpty(lastFullOperation))
            {
                PerformLastFullOperation();
                return;
            }
            else
            {
                txtResult.Text = "Error: No operation selected";
                ResetCalculatorState();
                return;
            }
        }
        else
        {
            ResetCalculatorState();
            return;
        }
    }

    if (!decimal.TryParse(txtResult.Text, out decimal currentNumber))
    {
        txtResult.Text = "Error: Invalid Input";
        ResetCalculatorState();
        return;
    }

    if (newNumber && equalsPressed)
    {
        if (!string.IsNullOrEmpty(lastOperation))
        {
            //txtResult.Text = "Error: incomplete operation";
            ResetCalculatorState();
            return;
        }
        else
        {
            PerformLastFullOperation();
            return;
        }
    }

    if (equalsPressed && !string.IsNullOrEmpty(lastFullOperation))
    {
        PerformLastFullOperation();
        return;
    }

    lastSecondOperand = currentNumber;

    try
    {
                double doubleResultValue = Convert.ToDouble(resultValue);
                double doubleCurrentNumber = Convert.ToDouble(currentNumber);
        switch (lastOperation)
        {
            case "+":
                txtResult.Text = (resultValue + currentNumber).ToString();
                break;
            case "-":
                txtResult.Text = (resultValue - currentNumber).ToString();
                break;
            case "*":
                txtResult.Text = (resultValue * currentNumber).ToString();
                break;
            case "/":
                if (currentNumber == 0)
                {
                    txtResult.Text = "Error: Cannot divide by zero";
                    ResetCalculatorState();
                    return;
                }
                txtResult.Text = (resultValue / currentNumber).ToString();
                break;
            case "x^y":
                txtResult.Text = Convert.ToString(Math.Pow(Convert.ToDouble(resultValue), Convert.ToDouble(currentNumber)));
                break;
            case "Mod":
                txtResult.Text = (resultValue % currentNumber).ToString();
                break;
            case "&":
                txtResult.Text = ((int)resultValue & (int)currentNumber).ToString();
                break;
            case "|":
                txtResult.Text = ((int)resultValue | (int)currentNumber).ToString();
                break;
            case "^":
                txtResult.Text = ((int)resultValue ^ (int)currentNumber).ToString();
                break;
                    case "ⁿ√x":
                        double baseVal = Convert.ToDouble(resultValue); 
                        double degree = Convert.ToDouble(currentNumber);

                        if (degree != Math.Floor(degree) || degree <= 0) 
                        {
                            txtResult.Text = "Error: Root degree must be a positive integer.";
                            ResetCalculatorState();
                            return;
                        }

                        double result;
                        if (baseVal < 0 && (int)degree % 2 == 0)
                        {
                            txtResult.Text = "Error: Cannot take an even root of a negative number.";
                            ResetCalculatorState();
                            return;
                        }
                        else if (baseVal < 0 && (int)degree % 2 != 0) 
                        {

                            result = -Math.Pow(Math.Abs(baseVal), 1.0 / degree);
                        }
                        else
                        {
                            result = Math.Pow(baseVal, 1.0 / degree);
                        }

                        if (double.IsNaN(result) || double.IsInfinity(result))
                        {
                            txtResult.Text = "Error: Result is undefined or too extreme.";
                            ResetCalculatorState();
                            return;
                        }

                        try
                        {
                            decimal decimalResult = Convert.ToDecimal(result);
                            txtResult.Text = decimalResult.ToString();
                        }
                        catch (OverflowException)
                        {
                            txtResult.Text = "Error: Result is too large/small to represent as decimal.";
                            ResetCalculatorState();
                            return;
                        }
                        catch (Exception ex)
                        {
                            txtResult.Text = $"Error: {ex.Message}";
                            ResetCalculatorState();
                            return;
                        }
                        break;





                    case "GCD":
                txtResult.Text = GCD((int)resultValue, (int)currentNumber).ToString();
                break;
            case "LCM":
                txtResult.Text = LCM((int)resultValue, (int)currentNumber).ToString();
                break;
                    case "log(x,y)":
                        if (doubleCurrentNumber <= 0 || doubleCurrentNumber == 1) 
                        {
                            txtResult.Text = "Error: Invalid base for logarithm";
                            ResetCalculatorState();
                            return;
                        }
                        if (doubleResultValue <= 0) 
                        {
                            txtResult.Text = "Error: Invalid input for logarithm";
                            ResetCalculatorState();
                            return;
                        }
                        txtResult.Text = Convert.ToString(Math.Log(doubleResultValue, doubleCurrentNumber));
                        break;
                    default:
                ResetCalculatorState();
                return;
        }

        if (decimal.TryParse(txtResult.Text, out decimal res))
        {
            resultValue = res;
        }
        else
        {
            txtResult.Text = "Error: Calculation resulted in invalid number";
            ResetCalculatorState();
            return;
        }

        newNumber = true;
        equalsPressed = true;
        operationClicked = false;

        lastFullOperation = $"{firstOperandBeforeOperation} {lastOperation} {lastSecondOperand}";
        lastInput = lastSecondOperand;

        UpdateExpressionText(); 

        firstOperandBeforeOperation = txtResult.Text;  
    }
    catch (OverflowException)
    {
        txtResult.Text = "Error: Overflow Error";
        ResetCalculatorState();
        return;
    }
    catch (Exception ex)
    {
        txtResult.Text = $"Error: {ex.Message}";
        ResetCalculatorState();
        return;
    }
}


private void ResetCalculatorState()
{
    resultValue = 0;
    lastOperation = "";
    newNumber = true;
    equalsPressed = false;
    lastFullOperation = "";
    currentExpression = "";
    firstOperandBeforeOperation = "";
    operationClicked = false;
    lastSecondOperand = 0; 
    txtExpression.Text = "";
}




        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            txtResult.Text = "";
            resultValue = 0;
            lastOperation = "";
            newNumber = true;
            equalsPressed = false;
            lastFullOperation = "";
            currentExpression = "";
            txtExpression.Text = "";
            firstOperandBeforeOperation = "";
            operationClicked = false;
            decimalPointEntered = false;
        }

        private void ClearEntry_Click(object sender, RoutedEventArgs e)
        {
            txtResult.Text = "";
            newNumber = true;
            equalsPressed = false;
            decimalPointEntered = false;
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                txtResult.Text = txtResult.Text.Substring(0, txtResult.Text.Length - 1);
                if (string.IsNullOrEmpty(txtResult.Text))
                {
                    newNumber = true;
                    equalsPressed = false;
                }
                UpdateExpressionText();
            }
        }

        private void PlusMinus_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal currentValue))
                {
                    txtResult.Text = (-currentValue).ToString();
                    newNumber = true;
                    UpdateExpressionText();
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }

            private void Inverse_Click(object sender, RoutedEventArgs e)
    {
        PerformUnaryOperation("1/x", (x) =>
        {
            if (x == 0)
            {
                throw new ArgumentException("Cannot divide by zero"); 
            }
            return 1 / x;
        });
    }
    


            private void Sqrt_Click(object sender, RoutedEventArgs e)
    {
        PerformUnaryOperation("sqrt", (x) =>
        {
            if (x < 0)
            {
                throw new ArgumentException("Invalid input for sqrt (must be non-negative)");
            }
            return Convert.ToDecimal(Math.Sqrt(Convert.ToDouble(x)));
        });
    }
    


        private void Square_Click(object sender, RoutedEventArgs e)
        {
            PerformUnaryOperation("x^2", (x) => x * x);
        }

        private void Cube_Click(object sender, RoutedEventArgs e)
        {
            PerformUnaryOperation("x^3", (x) => x * x * x);
        }

        private void XToY_Click(object sender, RoutedEventArgs e)
        {
            Operation_Click(sender, e);
        }

        private void NthRoot_Click(object sender, RoutedEventArgs e)
        {
            Operation_Click(sender, e);
        }


        private void TenToX_Click(object sender, RoutedEventArgs e)
        {
            PerformUnaryOperation("10^x", (x) => Convert.ToDecimal(Math.Pow(10, Convert.ToDouble(x))));
        }

        private void EToX_Click(object sender, RoutedEventArgs e)
        {
            PerformUnaryOperation("e^x", (x) => Convert.ToDecimal(Math.Pow(Math.E, Convert.ToDouble(x))));
        }

            private void Ln_Click(object sender, RoutedEventArgs e)
    {
        PerformUnaryOperation("ln", (x) =>
        {
            if (x <= 0)
            {
                throw new ArgumentException("Invalid input for ln (must be positive)");
            }
            return Convert.ToDecimal(Math.Log(Convert.ToDouble(x)));
        });
    }
    


            private void Log_Click(object sender, RoutedEventArgs e)
    {
        PerformUnaryOperation("log", (x) =>
        {
            if (x <= 0)
            {
                throw new ArgumentException("Invalid input for log (must be positive)"); 
            }
            return Convert.ToDecimal(Math.Log10(Convert.ToDouble(x)));
        });
    }
    


        private void Sin_Click(object sender, RoutedEventArgs e)
        {
            PerformTrigonometricFunction("sin", (x) => Convert.ToDecimal(Math.Sin(Convert.ToDouble(x))));
        }

        private void Cos_Click(object sender, RoutedEventArgs e)
        {
            PerformTrigonometricFunction("cos", (x) => Convert.ToDecimal(Math.Cos(Convert.ToDouble(x))));
        }

        private void Tan_Click(object sender, RoutedEventArgs e)
        {
            PerformTrigonometricFunction("tan", (x) => Convert.ToDecimal(Math.Tan(Convert.ToDouble(x))));
        }

        private void ArcSin_Click(object sender, RoutedEventArgs e)
        {
            PerformArcTrigonometricFunction("arcsin", (x) => Convert.ToDecimal(Math.Asin(Convert.ToDouble(x))));
        }

        private void ArcCos_Click(object sender, RoutedEventArgs e)
        {
            PerformArcTrigonometricFunction("arccos", (x) => Convert.ToDecimal(Math.Acos(Convert.ToDouble(x))));
        }

        private void ArcTan_Click(object sender, RoutedEventArgs e)
        {
            PerformArcTrigonometricFunction("arctan", (x) => Convert.ToDecimal(Math.Atan(Convert.ToDouble(x))));
        }

        private void Deg_Click(object sender, RoutedEventArgs e)
        {
            isDegreeMode = true;
            UpdateButtonStates();
        }

        private void Rad_Click(object sender, RoutedEventArgs e)
        {
            isDegreeMode = false;
            UpdateButtonStates();
        }

        private void Factorial_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal currentValue))
                {
                    if (currentValue >= 0 && currentValue <= 20 && currentValue == (int)currentValue)
                    {
                        decimal factorial = 1;
                        for (int i = 2; i <= currentValue; i++)
                        {
                            factorial *= i;
                        }
                        txtResult.Text = factorial.ToString();
                        UpdateExpressionText($"fact({currentValue})");
                    }
                    else
                    {
                        txtResult.Text = "Invalid input for factorial (must be a non-negative integer <= 20)";
                    }
                    newNumber = true;
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }

            }
        }

        private void Rand_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            string randValue = Convert.ToDecimal(random.NextDouble()).ToString();
            HandleConstantInput(randValue, "rand()");
        }

        private void Pi_Click(object sender, RoutedEventArgs e)
        {
            string piValue = Convert.ToString(Math.PI);
            HandleConstantInput(piValue, "π");
        }

        private void E_Click(object sender, RoutedEventArgs e)
        {
            string eValue = Convert.ToString(Math.E);
            HandleConstantInput(eValue, "e");
        }

        private void Mod_Click(object sender, RoutedEventArgs e)
        {
            Operation_Click(sender, e);
        }
        private void Exp_Click(object sender, RoutedEventArgs e)
        {
            PerformUnaryOperation("exp", (x) => Convert.ToDecimal(Math.Exp(Convert.ToDouble(x))));

        }

        private void BIN_Click(object sender, RoutedEventArgs e)
        {
            PerformBaseConversion(2, "BIN");
        }

        private void OCT_Click(object sender, RoutedEventArgs e)
        {
            PerformBaseConversion(8, "OCT");
        }

        private void DEC_Click(object sender, RoutedEventArgs e)
        {
            PerformBaseConversion(10, "DEC");
        }

        private void HEX_Click(object sender, RoutedEventArgs e)
        {
            PerformBaseConversion(16, "HEX");
        }

        private void AND_Click(object sender, RoutedEventArgs e)
        {
            PerformBitwiseOperation("&");
        }

        private void OR_Click(object sender, RoutedEventArgs e)
        {
            PerformBitwiseOperation("|");
        }

        private void XOR_Click(object sender, RoutedEventArgs e)
        {
            PerformBitwiseOperation("^");
        }

        private void NOT_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (int.TryParse(txtResult.Text, out int currentValue))
                {
                    txtResult.Text = (~currentValue).ToString();
                    newNumber = true;
                    UpdateExpressionText($"not({currentValue})");
                }
                else
                {
                    txtResult.Text = "Invalid Input (must be an integer)";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }
        private void Grad_Click(object sender, RoutedEventArgs e)
        {
            PerformUnaryOperation("grad", (x) => x * 10 / 9);
        }
        private void MC_Click(object sender, RoutedEventArgs e)
        {
            memoryValue = 0;
            UpdateExpressionText();
        }

        private void MR_Click(object sender, RoutedEventArgs e)
        {
            txtResult.Text = memoryValue.ToString();
            newNumber = true;
            UpdateExpressionText($"MR");

        }

        private void MPlus_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal addValue))
                {
                    memoryValue += addValue;
                    UpdateExpressionText();
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }

        private void MMinus_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal subtractValue))
                {
                    memoryValue -= subtractValue;
                    UpdateExpressionText();
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }

        private void MS_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal setValue))
                {
                    memoryValue = setValue;
                    UpdateExpressionText();
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }

        private void GCD_Click(object sender, RoutedEventArgs e)
        {
            Operation_Click(sender, e);
        }

        private void LCM_Click(object sender, RoutedEventArgs e)
        {
            Operation_Click(sender, e);
        }

        private void LogXY_Click(object sender, RoutedEventArgs e)
        {
            Operation_Click(sender, e);
        }

        private void PerformBitwiseOperation(string operation)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (!int.TryParse(txtResult.Text, out int currentValue))
                {
                    txtResult.Text = "Invalid Input (must be an integer)";
                    newNumber = true;
                    equalsPressed = false;
                    return;
                }

                if (!operationClicked && !newNumber)
                {
                    Equals();
                }

                resultValue = currentValue;
                lastOperation = operation;
                firstOperandBeforeOperation = txtResult.Text;
                currentExpression = $"{firstOperandBeforeOperation} {lastOperation}";
                newNumber = true;
                equalsPressed = false;
                operationClicked = true;
                UpdateExpressionText();
            }
        }

        private void UpdateButtonStates()
        {
            Button degButton = FindButtonByContent("Deg");
            Button radButton = FindButtonByContent("Rad");

            if (degButton != null && radButton != null)
            {
                degButton.Background = isDegreeMode ? Brushes.Green : (Brush)FindResource("ButtonBackground");
                radButton.Background = !isDegreeMode ? Brushes.Green : (Brush)FindResource("ButtonBackground");
            }
        }

        private Button FindButtonByContent(string content)
        {
            if (Content is Grid mainGrid && mainGrid.Children[2] is Grid buttonGrid)
            {
                foreach (UIElement element in buttonGrid.Children)
                {
                    if (element is Button button && button.Content.ToString() == content)
                    {
                        return button;
                    }
                }
            }
            return null;
        }

        private void UpdateExpressionText(string customExpression = null)
        {
            if (customExpression != null)
            {
                txtExpression.Text = customExpression;
                return;
            }

            if (operationClicked)
            {
                if (!newNumber)
                {
                    txtExpression.Text = $"{currentExpression} {txtResult.Text}";
                }
                else
                {
                    txtExpression.Text = currentExpression;
                }
            }
            else if (equalsPressed)
            {
                if (!string.IsNullOrEmpty(lastFullOperation))
                {
                    txtExpression.Text = $"{firstOperandBeforeOperation} {lastOperation} {lastInput} =";
                }
                else
                {
                    txtExpression.Text = txtResult.Text + " ="; // Fix
                }
            }
            else
            {
                txtExpression.Text = txtResult.Text;
            }
        }


        private void PerformUnaryOperation(string operationName, Func<decimal, decimal> operation)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal currentValue))
                {
                    try
                    {
                        decimal result = operation(currentValue);
                        txtResult.Text = result.ToString();
                        newNumber = true;
                        UpdateExpressionText($"{operationName}({currentValue})");
                    }
                    catch (Exception ex)
                    {
                        txtResult.Text = $"Error: {ex.Message}";
                        newNumber = true;
                    }
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }


        private void PerformTrigonometricFunction(string operationName, Func<decimal, decimal> operation)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal currentValue))
                {
                    decimal angleInRadians = isDegreeMode ? currentValue * Convert.ToDecimal(Math.PI) / 180 : currentValue;
                    try
                    {
                        decimal result = operation(angleInRadians);
                        txtResult.Text = result.ToString();
                        newNumber = true;
                        UpdateExpressionText($"{operationName}({currentValue})");
                    }
                    catch (Exception ex)
                    {
                        txtResult.Text = $"Error: {ex.Message}";
                        newNumber = true;
                    }
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }

        private void PerformArcTrigonometricFunction(string operationName, Func<decimal, decimal> operation)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (decimal.TryParse(txtResult.Text, out decimal currentValue))
                {
                    if (currentValue >= -1 && currentValue <= 1)
                    {
                        decimal angleInRadians = operation(currentValue);
                        txtResult.Text = (isDegreeMode ? angleInRadians * 180 / Convert.ToDecimal(Math.PI) : angleInRadians).ToString();
                    }
                    else
                    {
                        txtResult.Text = "Invalid input (value must be between -1 and 1)";
                    }
                    newNumber = true;
                    UpdateExpressionText($"{operationName}({currentValue})");
                }
                else
                {
                    txtResult.Text = "Invalid Input";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }

        private void PerformBaseConversion(int baseValue, string operationName)
        {
            if (!string.IsNullOrEmpty(txtResult.Text))
            {
                if (int.TryParse(txtResult.Text, out int currentValue))
                {
                    txtResult.Text = Convert.ToString(currentValue, baseValue).ToUpper();
                    newNumber = true;
                    UpdateExpressionText($"{operationName}({currentValue})");
                }
                else
                {
                    txtResult.Text = "Invalid Input (must be an integer)";
                    newNumber = true;
                    equalsPressed = false;
                }
            }
        }

        private void PerformLastFullOperation()
        {
            if (!string.IsNullOrEmpty(lastFullOperation))
            {
                if (!decimal.TryParse(firstOperandBeforeOperation, out decimal operand1) || !decimal.TryParse(lastInput.ToString(), out decimal operand2))
                {
                    txtResult.Text = "Invalid Input in Last Operation";
                    newNumber = true;
                    equalsPressed = false;
                    return;
                }

                string expression = $"{firstOperandBeforeOperation} {lastOperation} {operand2} =";

                try
                {
                    switch (lastOperation)
                    {
                        case "+":
                            txtResult.Text = (operand1 + operand2).ToString();
                            break;
                        case "-":
                            txtResult.Text = (operand1 - operand2).ToString();
                            break;
                        case "*":
                            txtResult.Text = (operand1 * operand2).ToString();
                            break;
                        case "/":
                            if (operand2 == 0)
                            {
                                txtResult.Text = "Cannot divide by zero";
                                return;
                            }
                            txtResult.Text = (operand1 / operand2).ToString();
                            break;
                        case "x^y":
                            txtResult.Text = Convert.ToString(Math.Pow(Convert.ToDouble(operand1), Convert.ToDouble(operand2)));
                            break;
                        case "Mod":
                            txtResult.Text = (operand1 % operand2).ToString();
                            break;
                        case "&":
                            txtResult.Text = ((int)operand1 & (int)operand2).ToString();
                            break;
                        case "|":
                            txtResult.Text = ((int)operand1 | (int)operand2).ToString();
                            break;
                        case "^":
                            txtResult.Text = ((int)operand1 ^ (int)operand2).ToString();
                            break;
                        case "GCD":
                            txtResult.Text = GCD((int)operand1, (int)operand2).ToString();
                            break;
                        case "LCM":
                            txtResult.Text = LCM((int)operand1, (int)operand2).ToString();
                            break;
                        case "log(x,y)":
                            if (operand2 <= 0 || operand2 == 1)
                            {
                                txtResult.Text = "Invalid base for logarithm";
                                return;
                            }
                            if (operand1 <= 0)
                            {
                                txtResult.Text = "Invalid input for logarithm";
                                return;
                            }
                            txtResult.Text = Convert.ToString(Math.Log(Convert.ToDouble(operand1), Convert.ToDouble(operand2)));
                            break;
                        default:
                            txtResult.Text = "Error: Unknown Operation";
                            return;
                    }
                }
                catch (OverflowException)
                {
                    txtResult.Text = "Overflow Error";
                    return;
                }
                catch (Exception ex)
                {
                    txtResult.Text = $"Error: {ex.Message}";
                    return;
                }

                if (decimal.TryParse(txtResult.Text, out decimal res))
                {
                    resultValue = res;
                }

                lastFullOperation = $"{operand1} {lastOperation} {operand2}";
                lastInput = operand2;
                firstOperandBeforeOperation = txtResult.Text;

                UpdateExpressionText(expression);
            }
        }

        private int GCD(int a, int b)
        {
            while (b != 0)
            {
                int temp = b;
                b = a % b;
                a = temp;
            }
            return a;
        }

        private int LCM(int a, int b)
        {
            return (a / GCD(a, b)) * b;
        }

        private void HandleConstantInput(string value, string expressionText)
        {
            if (decimal.TryParse(value, out decimal parsedValue))
            {
                txtResult.Text = value;
                lastInput = parsedValue;
                newNumber = true;

                if (operationClicked)
                {
                    UpdateExpressionText(currentExpression + " " + expressionText);
                }
                else
                {
                    UpdateExpressionText(expressionText);
                }
            }
            else
            {
                txtResult.Text = "Invalid Constant Value";
                newNumber = true;
                equalsPressed = false;
            }
        }
    }
}
