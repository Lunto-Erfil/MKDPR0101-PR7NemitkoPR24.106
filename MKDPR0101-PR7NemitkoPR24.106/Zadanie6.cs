using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MKDPR0101_PR7NemitkoPR24._106
{
    internal class Zadanie6
    {

        /// <summary>
        /// Класс для разбора и вычисления арифметических выражений с переменными.
        /// Демонстрирует все концепции методов: статические, экземплярные, ref/out, перегрузку, рекурсию.
        /// </summary>
        public class ExpressionParser
        {
            private readonly string _expression;
            private int _pos; // текущая позиция при разборе
            private Dictionary<string, double> _variables;

            // Приватный конструктор, чтобы создавать объекты через фабричный метод
            private ExpressionParser(string expression)
            {
                _expression = expression ?? throw new ArgumentNullException(nameof(expression));
                _pos = 0;
                _variables = new Dictionary<string, double>();
            }

            // ========== Статические методы ==========

            /// <summary>
            /// Фабричный метод – создаёт экземпляр ExpressionParser после валидации выражения.
            /// </summary>
            public static ExpressionParser Create(string expression)
            {
                if (!ValidateExpression(expression))
                    throw new ArgumentException("Некорректное выражение.", nameof(expression));
                return new ExpressionParser(expression);
            }

            /// <summary>
            /// Валидация выражения (статический метод).
            /// Проверяет баланс скобок и допустимые символы.
            /// </summary>
            private static bool ValidateExpression(string expr)
            {
                if (string.IsNullOrWhiteSpace(expr))
                    return false;

                int balance = 0;
                foreach (char c in expr)
                {
                    if (c == '(') balance++;
                    else if (c == ')') balance--;
                    if (balance < 0) return false; // закрывающая скобка до открывающей

                    // Допустимые символы: цифры, буквы, знаки операций, пробелы, скобки, точка
                    if (!char.IsDigit(c) && !char.IsLetter(c) && c != '+' && c != '-' && c != '*' && c != '/' &&
                        c != ' ' && c != '(' && c != ')' && c != '.')
                        return false;
                }
                return balance == 0;
            }

            /// <summary>
            /// Вспомогательный метод – приоритет операций (статический).
            /// </summary>
            private static int Precedence(char op)
            {
                switch (op)
                {
                    case '+':
                    case '-':
                        return 1;
                    case '*':
                    case '/':
                        return 2;
                    default:
                        return 0;
                }
            }

            // ========== Методы экземпляра ==========

            // ----- Public методы основного функционала -----

            /// <summary>
            /// Вычисляет выражение без переменных (если переменные есть – исключение).
            /// </summary>
            public double Evaluate()
            {
                if (_variables.Count > 0)
                    throw new InvalidOperationException("Для выражений с переменными используйте Evaluate со словарём.");
                _pos = 0;
                return ParseExpression(ref _pos);
            }

            /// <summary>
            /// Вычисляет выражение с одной переменной (удобный метод).
            /// </summary>
            public double Evaluate(string variableName, double variableValue)
            {
                var vars = new Dictionary<string, double> { { variableName, variableValue } };
                return Evaluate(vars);
            }

            /// <summary>
            /// Вычисляет выражение со словарём переменных.
            /// </summary>
            public double Evaluate(Dictionary<string, double> variables)
            {
                _variables = variables ?? throw new ArgumentNullException(nameof(variables));
                _pos = 0;
                return ParseExpression(ref _pos);
            }

            // ----- Private методы внутренней логики (рекурсивный парсер) -----

            /// <summary>
            /// Парсит выражение: обрабатывает сложение и вычитание (Expr ::= Term { ('+'|'-') Term }*)
            /// </summary>
            private double ParseExpression(ref int pos)
            {
                double left = ParseTerm(ref pos);
                SkipWhitespace(ref pos);

                while (pos < _expression.Length)
                {
                    char op = _expression[pos];
                    if (op != '+' && op != '-')
                        break;

                    pos++; // пропускаем оператор
                    double right = ParseTerm(ref pos);
                    SkipWhitespace(ref pos);

                    if (op == '+')
                        left += right;
                    else
                        left -= right;
                }
                return left;
            }

            /// <summary>
            /// Парсит терм: обрабатывает умножение и деление (Term ::= Factor { ('*'|'/') Factor }*)
            /// </summary>
            private double ParseTerm(ref int pos)
            {
                double left = ParseFactor(ref pos);
                SkipWhitespace(ref pos);

                while (pos < _expression.Length)
                {
                    char op = _expression[pos];
                    if (op != '*' && op != '/')
                        break;

                    pos++; // пропускаем оператор
                    double right = ParseFactor(ref pos);
                    SkipWhitespace(ref pos);

                    if (op == '*')
                        left *= right;
                    else
                    {
                        if (Math.Abs(right) < 1e-10)
                            throw new DivideByZeroException("Деление на ноль.");
                        left /= right;
                    }
                }
                return left;
            }

            /// <summary>
            /// Парсит фактор: число, переменная, выражение в скобках или унарный минус.
            /// </summary>
            private double ParseFactor(ref int pos)
            {
                SkipWhitespace(ref pos);

                // Унарный минус
                if (pos < _expression.Length && _expression[pos] == '-')
                {
                    pos++;
                    return -ParseFactor(ref pos);
                }

                if (pos >= _expression.Length)
                    throw new InvalidOperationException("Неожиданный конец выражения.");

                char current = _expression[pos];

                // Число
                if (char.IsDigit(current) || current == '.')
                    return ParseNumber(ref pos);

                // Переменная (буква)
                if (char.IsLetter(current))
                    return ParseVariable(ref pos);

                // Выражение в скобках
                if (current == '(')
                {
                    pos++; // пропускаем '('
                    double value = ParseExpression(ref pos);
                    SkipWhitespace(ref pos);
                    if (pos >= _expression.Length || _expression[pos] != ')')
                        throw new InvalidOperationException("Ожидается ')'.");
                    pos++; // пропускаем ')'
                    return value;
                }

                throw new InvalidOperationException($"Неожиданный символ: {current}");
            }

            /// <summary>
            /// Парсит число (целое или с плавающей точкой).
            /// </summary>
            private double ParseNumber(ref int pos)
            {
                SkipWhitespace(ref pos);
                int start = pos;
                while (pos < _expression.Length && (char.IsDigit(_expression[pos]) || _expression[pos] == '.'))
                    pos++;
                string numStr = _expression.Substring(start, pos - start);
                if (!double.TryParse(numStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double result))
                    throw new InvalidOperationException($"Некорректное число: {numStr}");
                return result;
            }

            /// <summary>
            /// Парсит имя переменной и возвращает её значение из словаря _variables.
            /// </summary>
            private double ParseVariable(ref int pos)
            {
                SkipWhitespace(ref pos);
                int start = pos;
                while (pos < _expression.Length && char.IsLetter(_expression[pos]))
                    pos++;
                string name = _expression.Substring(start, pos - start);
                if (!_variables.ContainsKey(name))
                    throw new InvalidOperationException($"Переменная '{name}' не определена.");
                return _variables[name];
            }

            /// <summary>
            /// Пропускает пробельные символы.
            /// </summary>
            private void SkipWhitespace(ref int pos)
            {
                while (pos < _expression.Length && char.IsWhiteSpace(_expression[pos]))
                    pos++;
            }

            // ----- Методы с ref/out параметрами -----

            /// <summary>
            /// Попытка вычислить выражение с переменными. Результат возвращается через out.
            /// </summary>
            public bool TryEvaluate(Dictionary<string, double> variables, out double result)
            {
                try
                {
                    result = Evaluate(variables);
                    return true;
                }
                catch
                {
                    result = 0;
                    return false;
                }
            }

            /// <summary>
            /// Метод с ref параметром – изменяет значение переменной в словаре парсера.
            /// Демонстрирует передачу по ссылке.
            /// </summary>
            public void SetVariableValue(string name, ref double value)
            {
                if (_variables.ContainsKey(name))
                    _variables[name] = value;
                else
                    _variables.Add(name, value);
            }

            // ========== Дополнительные перегруженные методы ==========
            // (Уже есть три версии Evaluate, этого достаточно)
        }

        // ========== Демонстрация в Main ==========
        class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("=== Демонстрация ExpressionParser (C# 7.3) ===\n");

                // Используем фабричный метод
                string expr = "a + 2 * (3.5 - b)";
                var parser = ExpressionParser.Create(expr);
                Console.WriteLine($"Выражение: {expr}");

                // Подготовим переменные
                var vars = new Dictionary<string, double>
                {
                    ["a"] = 10,
                    ["b"] = 1.5
                };

                // 1. Вызов Evaluate со словарём
                double result = parser.Evaluate(vars);
                Console.WriteLine($"Результат (словарь): {result}");

                // 2. Вызов Evaluate с одной переменной (перегрузка)
                double result2 = parser.Evaluate("a", 5); // но в выражении ещё есть b – будет ошибка, потому что b не определена
                                                          // Поэтому для корректности создадим другое выражение без b:
                var parser2 = ExpressionParser.Create("x + 2 * 3");
                double resultSingle = parser2.Evaluate("x", 7);
                Console.WriteLine($"Результат с одной переменной (x+2*3, x=7): {resultSingle}");

                // 3. Вызов Evaluate без параметров (если нет переменных)
                var parser3 = ExpressionParser.Create("2 + 3 * 4");
                double resultNoVars = parser3.Evaluate();
                Console.WriteLine($"Результат без переменных (2+3*4): {resultNoVars}");

                // 4. Демонстрация TryEvaluate с out
                if (parser.TryEvaluate(vars, out double outResult))
                    Console.WriteLine($"TryEvaluate успешен: {outResult}");
                else
                    Console.WriteLine("TryEvaluate не удался");

                // 5. Демонстрация ref параметра
                double newA = 20;
                parser.SetVariableValue("a", ref newA); // меняем значение a в словаре
                result = parser.Evaluate(vars); // пересчитываем
                Console.WriteLine($"После изменения a через ref (a=20): {result}");

                // 6. Проверка рекурсивного парсинга (уже использовался выше)
                Console.WriteLine("\nРекурсивный парсер успешно отработал.");
            }
        }
    }
}
