using System.Linq;
using UnityEngine;
public class EvenArraySum : MonoBehaviour
{
    /// <summary>
    /// Обработчик события нажатия кнопки "Сумма чётных чисел массива"
    /// </summary>
    public void Calculate()
    {
        int[] numbers = { 81, 22, 13, 54, 10, 34, 15, 26, 71, 68 }; // Массив исходных значений
        int expectedResult = 214; // Ожидаемый правильный результат
        int actualResult = SumEvens(numbers);

        string message = expectedResult == actualResult 
                          ? "Результат верный" 
                          : $"Результат неверный, ожидался {expectedResult}";
                    
        Debug.Log($"Сумма чётных чисел в массиве: {actualResult}, {message}");
    }

    /// <summary>
    /// Сумма чётных элементов массива
    /// </summary>
    /// <param name="numbers">Исходный массив целых чисел</param>
    /// <returns>Сумма чётных элементов массива</returns>
    private int SumEvens(int[] numbers)
    {
        int sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }
        return sum;
    }
}
