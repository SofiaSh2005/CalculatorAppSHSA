using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace CalculatorAppSHSA
{
    public partial class MainPage : ContentPage
    {
        // Переменные для выполнения вычислений

        private double savedValue = 0;
        private string currentOperator = "";
        private bool startNewInput = true;

        // Списки истории вычислений и памяти

        private readonly List<(string Expression, double Result)> calculations = new();
        private readonly List<double> memoryValues = new();

        private bool historyMode = true;

        private readonly CultureInfo numberCulture =
            CultureInfo.GetCultureInfo("ru-RU");

        public MainPage()
        {
            InitializeComponent();
            RefreshPanel();
        }

        // Получение числа с дисплея

        private double GetValue()
        {
            if (double.TryParse(ResultLabel.Text,
                NumberStyles.Float, numberCulture, out double value))
            {
                return value;
            }

            return 0;
        }

        // Вывод числа на дисплей

        private void SetValue(double value)
        {
            ResultLabel.Text = value.ToString("G15", numberCulture);
        }

        // Ввод цифр

        private void NumberClicked(object sender, EventArgs e)
        {
            if (sender is not Button button)
                return;

            if (startNewInput || ResultLabel.Text == "0")
            {
                ResultLabel.Text = button.Text;
                startNewInput = false;
            }
            else if (ResultLabel.Text.Length < 16)
            {
                ResultLabel.Text += button.Text;
            }
        }

        // Ввод десятичного разделителя

        private void DecimalClicked(object sender, EventArgs e)
        {
            if (startNewInput)
            {
                ResultLabel.Text = "0,";
                startNewInput = false;
            }
            else if (!ResultLabel.Text.Contains(","))
            {
                ResultLabel.Text += ",";
            }
        }

        // Выбор арифметической операции

        private void OperatorClicked(object sender, EventArgs e)
        {
            if (ResultLabel.Text == "Ошибка")
                return;

            if (sender is not Button button)
                return;

            if (currentOperator != "" && !startNewInput)
            {
                if (!ExecuteCalculation())
                    return;
            }

            savedValue = GetValue();
            currentOperator = button.Text;

            ExpressionLabel.Text =
                $"{savedValue.ToString(numberCulture)} {currentOperator}";

            startNewInput = true;
        }

        // Выполнение арифметического действия

        private double Calculate(double a, double b, string operation)
        {
            return operation switch
            {
                "+" => a + b,
                "−" => a - b,
                "×" => a * b,
                "÷" => b != 0
                    ? a / b
                    : throw new DivideByZeroException(),

                _ => b
            };
        }

        // Получение результата

        private bool ExecuteCalculation()
        {
            if (currentOperator == "" ||
                ResultLabel.Text == "Ошибка")
            {
                return false;
            }

            double secondValue = GetValue();

            try
            {
                double result = Calculate(
                    savedValue,
                    secondValue,
                    currentOperator);

                if (double.IsInfinity(result) || double.IsNaN(result))
                    throw new ArithmeticException();

                string expression =
                    $"{savedValue.ToString(numberCulture)} " +
                    $"{currentOperator} " +
                    $"{secondValue.ToString(numberCulture)} =";

                SetValue(result);

                ExpressionLabel.Text = expression;

                AddHistory(expression, result);

                savedValue = result;
                currentOperator = "";
                startNewInput = true;

                return true;
            }
            catch (ArithmeticException)
            {
                ShowError();
                return false;
            }
        }

        // Кнопка равенства

        private void EqualsClicked(object sender, EventArgs e)
        {
            ExecuteCalculation();
        }

        // Полная очистка калькулятора

        private void ClearAll(object sender, EventArgs e)
        {
            ResultLabel.Text = "0";
            ExpressionLabel.Text = "";

            savedValue = 0;
            currentOperator = "";
            startNewInput = true;
        }

        // Очистка текущего числа

        private void ClearEntry(object sender, EventArgs e)
        {
            ResultLabel.Text = "0";
            startNewInput = true;
        }

        // Удаление последнего символа

        private void DeleteLast(object sender, EventArgs e)
        {
            if (startNewInput)
                return;

            string text = ResultLabel.Text;

            if (text.Length > 1)
            {
                text = text.Remove(text.Length - 1);

                ResultLabel.Text = text == "-" ? "0" : text;
            }
            else
            {
                ResultLabel.Text = "0";
                startNewInput = true;
            }
        }

        // Изменение знака числа

        private void ChangeSign(object sender, EventArgs e)
        {
            if (ResultLabel.Text != "Ошибка")
                SetValue(-GetValue());
        }

        // Вычисление процентов

        private void PercentClicked(object sender, EventArgs e)
        {
            if (ResultLabel.Text == "Ошибка")
                return;

            double value = GetValue();

            double result;

            if (currentOperator == "+" || currentOperator == "−")
            {
                result = savedValue * (value / 100);
            }
            else
            {
                result = value / 100;
            }

            if (double.IsInfinity(result) || double.IsNaN(result))
            {
                ShowError();
                return;
            }

            SetValue(result);

            startNewInput = false;
        }

        // Квадрат, корень и обратное число

        private void SpecialOperation(object sender, EventArgs e)
        {
            if (ResultLabel.Text == "Ошибка")
                return;

            if (sender is not Button button)
                return;

            double value = GetValue();
            double result;
            string expression;

            switch (button.Text)
            {
                case "x²":

                    result = Math.Pow(value, 2);
                    expression = $"({value.ToString(numberCulture)})²";
                    break;

                case "√x":

                    if (value < 0)
                    {
                        ShowError();
                        return;
                    }

                    result = Math.Sqrt(value);
                    expression = $"√({value.ToString(numberCulture)})";
                    break;

                case "1/x":

                    if (value == 0)
                    {
                        ShowError();
                        return;
                    }

                    result = 1 / value;
                    expression = $"1/({value.ToString(numberCulture)})";
                    break;

                default:
                    return;
            }

            if (double.IsInfinity(result) || double.IsNaN(result))
            {
                ShowError();
                return;
            }

            SetValue(result);

            ExpressionLabel.Text = expression;

            AddHistory(expression + " =", result);

            startNewInput = true;
        }

        // Обработка математических ошибок

        private void ShowError()
        {
            ResultLabel.Text = "Ошибка";
            ExpressionLabel.Text = "Недопустимая операция";

            savedValue = 0;
            currentOperator = "";
            startNewInput = true;
        }

        // Добавление вычисления в историю

        private void AddHistory(string expression, double result)
        {
            calculations.Insert(0, (expression, result));

            if (historyMode)
                RefreshPanel();
        }

        // Переключение на историю

        private void OpenHistory(object sender, EventArgs e)
        {
            historyMode = true;
            RefreshPanel();
        }

        // Переключение на память

        private void OpenMemory(object sender, EventArgs e)
        {
            historyMode = false;
            RefreshPanel();
        }

        // Обновление правой панели

        private void RefreshPanel()
        {
            RecordsPanel.Children.Clear();

            HistoryTab.BackgroundColor = historyMode
                ? Color.FromArgb("#CCDDF1")
                : Color.FromArgb("#E9EDF2");

            MemoryTab.BackgroundColor = historyMode
                ? Color.FromArgb("#E9EDF2")
                : Color.FromArgb("#CCDDF1");

            if (historyMode)
                DisplayHistory();
            else
                DisplayMemory();
        }

        // Вывод истории вычислений

        private void DisplayHistory()
        {
            if (calculations.Count == 0)
            {
                ShowEmptyMessage("История вычислений пуста");
                return;
            }

            foreach (var item in calculations)
            {
                Button historyItem = new Button
                {
                    Text = item.Expression + "\n" +
                           item.Result.ToString(numberCulture),

                    BackgroundColor = Colors.White,
                    TextColor = Colors.Black,
                    FontSize = 17,
                    Padding = 12
                };

                historyItem.Clicked += (sender, args) =>
                {
                    SetValue(item.Result);
                    ExpressionLabel.Text = item.Expression;
                    currentOperator = "";
                    startNewInput = true;
                };

                RecordsPanel.Children.Add(historyItem);
            }
        }

        // Сообщение о пустом списке

        private void ShowEmptyMessage(string message)
        {
            RecordsPanel.Children.Add(new Label
            {
                Text = message,
                TextColor = Colors.Gray,
                FontSize = 15,
                HorizontalTextAlignment = TextAlignment.Center,
                Margin = new Thickness(0, 20)
            });
        }

        // MS: сохранение числа в памяти

        private void MemorySave(object sender, EventArgs e)
        {
            if (ResultLabel.Text == "Ошибка")
                return;

            memoryValues.Insert(0, GetValue());

            historyMode = false;
            RefreshPanel();
        }

        // MR: получение числа из памяти

        private void MemoryRead(object sender, EventArgs e)
        {
            if (memoryValues.Count == 0)
                return;

            SetValue(memoryValues[0]);
            startNewInput = true;
        }

        // MC: очистка памяти

        private void MemoryClear(object sender, EventArgs e)
        {
            memoryValues.Clear();

            historyMode = false;
            RefreshPanel();
        }

        // M+: прибавление числа к памяти

        private void MemoryPlus(object sender, EventArgs e)
        {
            if (ResultLabel.Text == "Ошибка")
                return;

            if (memoryValues.Count == 0)
                memoryValues.Add(GetValue());
            else
                memoryValues[0] += GetValue();

            if (!historyMode)
                RefreshPanel();
        }

        // M-: вычитание числа из памяти

        private void MemoryMinus(object sender, EventArgs e)
        {
            if (ResultLabel.Text == "Ошибка")
                return;

            if (memoryValues.Count == 0)
                memoryValues.Add(-GetValue());
            else
                memoryValues[0] -= GetValue();

            if (!historyMode)
                RefreshPanel();
        }

        // Отображение сохранённых чисел

        private void DisplayMemory()
        {
            if (memoryValues.Count == 0)
            {
                ShowEmptyMessage("Память пуста");
                return;
            }

            for (int i = 0; i < memoryValues.Count; i++)
            {
                int index = i;
                double value = memoryValues[i];

                VerticalStackLayout card = new VerticalStackLayout
                {
                    BackgroundColor = Colors.White,
                    Padding = 8,
                    Spacing = 5
                };

                Button valueButton = new Button
                {
                    Text = value.ToString(numberCulture),
                    BackgroundColor = Colors.White,
                    TextColor = Colors.Black,
                    FontSize = 22
                };

                valueButton.Clicked += (sender, args) =>
                {
                    SetValue(value);
                    startNewInput = true;
                };

                card.Children.Add(valueButton);

                HorizontalStackLayout actions = new HorizontalStackLayout
                {
                    Spacing = 5,
                    HorizontalOptions = LayoutOptions.End
                };

                actions.Children.Add(CreateMemoryAction("MC", index));
                actions.Children.Add(CreateMemoryAction("M+", index));
                actions.Children.Add(CreateMemoryAction("M-", index));

                card.Children.Add(actions);

                RecordsPanel.Children.Add(card);
            }
        }

        // Создание кнопок управления отдельной записью памяти

        private Button CreateMemoryAction(string action, int index)
        {
            Button button = new Button
            {
                Text = action,
                FontSize = 13,
                BackgroundColor = Color.FromArgb("#DFE6EF"),
                TextColor = Colors.Black,
                Padding = new Thickness(10, 5)
            };

            button.Clicked += (sender, args) =>
            {
                if (index >= memoryValues.Count)
                    return;

                if (action == "MC")
                {
                    memoryValues.RemoveAt(index);
                }
                else if (ResultLabel.Text != "Ошибка")
                {
                    if (action == "M+")
                        memoryValues[index] += GetValue();

                    if (action == "M-")
                        memoryValues[index] -= GetValue();
                }

                RefreshPanel();
            };

            return button;
        }

        // Очистка выбранного списка

        private void ClearRecords(object sender, EventArgs e)
        {
            if (historyMode)
                calculations.Clear();
            else
                memoryValues.Clear();

            RefreshPanel();
        }
    }
}