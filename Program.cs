using System;
using System.Collections.Generic;
using System.Globalization;

namespace Лаба_7._2
{
    // мой
    public class TriangleResult
    {
        public string Type { get; set; } = "";
        public List<(int X, int Y)> Vertices { get; set; } = new();
    }

    public static class TriangleCalculator
    {
        private const float Eps = 1e-6f;
        private const int CanvasSize = 100;

        public static TriangleResult Calculate(string sideA, string sideB, string sideC)
        {
            var result = new TriangleResult();
            if (!TryParseSide(sideA, out float a) ||
                !TryParseSide(sideB, out float b) ||
                !TryParseSide(sideC, out float c))
            {
                result.Type = "";
                return result;
            }
            if (!IsTriangle(a, b, c))
            {
                result.Type = "не треугольник";
                return result;
            }
            result.Type = GetTriangleType(a, b, c);
            result.Vertices = ComputeVertices(a, b, c);
            return result;
        }

        private static bool TryParseSide(string input, out float value)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(input)) return false;
            if (!float.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return false;
            if (float.IsNaN(value) || float.IsInfinity(value)) return false;
            return value > 0;
        }

        private static bool IsTriangle(float a, float b, float c) => a + b > c && a + c > b && b + c > a;

        private static string GetTriangleType(float a, float b, float c)
        {
            bool eqAB = Math.Abs(a - b) < Eps;
            bool eqBC = Math.Abs(b - c) < Eps;
            bool eqCA = Math.Abs(c - a) < Eps;
            if (eqAB && eqBC) return "равносторонний";
            if (eqAB || eqBC || eqCA) return "равнобедренный";
            return "разносторонний";
        }

        private static List<(int X, int Y)> ComputeVertices(float a, float b, float c)
        {
            float x = (b * b + c * c - a * a) / (2 * c);
            float y = (float)Math.Sqrt(b * b - x * x);
            var local = new[] { (0f, 0f), (c, 0f), (x, y) };
            float minX = local[0].Item1, maxX = local[0].Item1;
            float minY = local[0].Item2, maxY = local[0].Item2;
            foreach (var p in local)
            {
                if (p.Item1 < minX) minX = p.Item1;
                if (p.Item1 > maxX) maxX = p.Item1;
                if (p.Item2 < minY) minY = p.Item2;
                if (p.Item2 > maxY) maxY = p.Item2;
            }
            float width = maxX - minX;
            float height = maxY - minY;
            if (width < Eps) width = 1;
            if (height < Eps) height = 1;
            var scaled = new List<(int X, int Y)>();
            foreach (var p in local)
            {
                int sx = (int)Math.Round((p.Item1 - minX) / width * CanvasSize);
                int sy = (int)Math.Round((p.Item2 - minY) / height * CanvasSize);
                sx = Math.Clamp(sx, 0, CanvasSize);
                sy = Math.Clamp(sy, 0, CanvasSize);
                scaled.Add((sx, sy));
            }
            return scaled;
        }
    }

    // чужой с 8 ошибками
    public static class TriangleCalculatorWrong
    {
        public static TriangleResult Calculate(string sideA, string sideB, string sideC)
        {
            var result = new TriangleResult();

            // оштбка 1: парсинг без CultureInfo.InvariantCulture (может не работать с точкой)
            // ошибка 2: при ошибке парсинга возвращается "не треугольник" вместо пустой строки
            if (!float.TryParse(sideA, out float a) ||
                !float.TryParse(sideB, out float b) ||
                !float.TryParse(sideC, out float c))
            {
                result.Type = "не треугольник";
                return result;
            }

            // ошибка 3: нет проверки на положительность чисел (отрицательные считаются валидными)
            // ошибка 4: неравенство треугольника использует >= вместо >
            if (a + b >= c && a + c >= b && b + c >= a)
            {
                // ошибка 5: сравнение float через == без эпсилон
                if (a == b && b == c)
                    result.Type = "равносторонний";
                else if (a == b || b == c || c == a)
                    result.Type = "равнобедренный";
                else
                    result.Type = "разносторонний";
            }
            else
            {
                result.Type = "не треугольник";
            }

            // дополнительная ошибка: координаты всегда фиксированные
            result.Vertices = new List<(int X, int Y)> { (0, 0), (1, 1), (2, 2) };
            return result;
        }
    }

    //тесты
    class Program
    {
        static int passedMy = 0, failedMy = 0;
        static int passedWrong = 0, failedWrong = 0;

        static void AssertEqual<T>(T actual, T expected, string testName, bool isMyProject = true)
        {
            if (Equals(actual, expected))
            {
                Console.WriteLine($"[OK] {testName}");
                if (isMyProject) passedMy++; else passedWrong++;
            }
            else
            {
                Console.WriteLine($"[FAIL] {testName}: ожидалось '{expected}', получено '{actual}'");
                if (isMyProject) failedMy++; else failedWrong++;
            }
        }

        static void AssertTrue(bool condition, string testName, bool isMyProject = true)
        {
            if (condition)
            {
                Console.WriteLine($"[OK] {testName}");
                if (isMyProject) passedMy++; else passedWrong++;
            }
            else
            {
                Console.WriteLine($"[FAIL] {testName}: условие ложно");
                if (isMyProject) failedMy++; else failedWrong++;
            }
        }

        static void TestProject(Func<string, string, string, TriangleResult> calculator, string projectName, bool isMyProject)
        {
            Console.WriteLine($"\n тесты: {projectName}\n");

            // 1. некорект данные
            AssertEqual(calculator(null, "3", "4").Type, "", "null логин", isMyProject);
            AssertEqual(calculator("", "3", "4").Type, "", "пустая строка", isMyProject);
            AssertEqual(calculator("abc", "3", "4").Type, "", "не число", isMyProject);
            AssertEqual(calculator("NaN", "4", "5").Type, "", "NaN", isMyProject);

            // 2. не треугольник
            AssertEqual(calculator("1", "1", "3").Type, "не треугольник", "1,1,3", isMyProject);
            AssertEqual(calculator("7", "3", "20").Type, "не треугольник", "7,3,20", isMyProject);
            AssertEqual(calculator("10", "2", "2").Type, "не треугольник", "10,2,2", isMyProject);
            AssertEqual(calculator("0.5", "0.5", "1.01").Type, "не треугольник", "0.5,0.5,1.01", isMyProject);

            // 3. равносторонние
            AssertEqual(calculator("7", "7", "7").Type, "равносторонний", "7,7,7", isMyProject);
            AssertEqual(calculator("3", "3", "3").Type, "равносторонний", "3,3,3", isMyProject);
            AssertEqual(calculator("0.1", "0.1", "0.1").Type, "равносторонний", "0.1,0.1,0.1", isMyProject);

            // 4. равнобедренные
            AssertEqual(calculator("5", "5", "6").Type, "равнобедренный", "5,5,6", isMyProject);
            AssertEqual(calculator("5", "6", "5").Type, "равнобедренный", "5,6,5", isMyProject);
            AssertEqual(calculator("6", "5", "5").Type, "равнобедренный", "6,5,5", isMyProject);

            // 5. разносторонние
            AssertEqual(calculator("3", "4", "5").Type, "разносторонний", "3,4,5", isMyProject);
            AssertEqual(calculator("5", "6", "7").Type, "разносторонний", "5,6,7", isMyProject);

            // 6. координаты в пределах от 0 до 100
            var res = calculator("3", "4", "5");
            bool allInRange = res.Vertices.TrueForAll(p => p.X >= 0 && p.X <= 100 && p.Y >= 0 && p.Y <= 100);
            AssertTrue(allInRange, "Координаты в границах 0..100", isMyProject);

            // 7. очень маленькие значения
            AssertEqual(calculator("0.0001", "0.0001", "0.0001").Type, "равносторонний", "0.0001 все стороны", isMyProject);
            AssertEqual(calculator("0.0001", "0.0001", "0.00015").Type, "равнобедренный", "0.0001,0.0001,0.00015", isMyProject);

            // 8. вырожденный треугольник (должен быть "не треугольник")
            AssertEqual(calculator("1", "2", "3").Type, "не треугольник", "1,2,3 (вырожденный)", isMyProject);
        }

        static void Main()
        {

            TestProject(TriangleCalculator.Calculate, "свой проект (правильный треугольник)", true);
            TestProject(TriangleCalculatorWrong.Calculate, "чужой проект (треугольник с ошибками)", false);

            Console.WriteLine($"\n тест для своего проекта: {passedMy} пройдено, {failedMy} не пройден");
            Console.WriteLine($" тест для чужого проекта: {passedWrong} пройдено, {failedWrong} не пройдено");
        }
    }
}