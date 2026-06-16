using System.Linq;
using OpenCover.Framework.Model;
using Unity.VisualScripting;
using UnityEngine;

public class SumOfEvenNumbersInRange : MonoBehaviour
{
    /// <summary>
    
    /// </summary>
    public void Calculate()
    {
        int min = 7;
        int max = 21;
        var expectedResult = 98;
        int result = SumEvens(min, max);

        string message = expectedResult == result 
                        ? "Результат верный" 
                        : $"Результат неверный, ожидалось {expectedResult}";
            
        Debug.Log($"Сумма чётных чисел в диапазоне от {min} до {max}: {result}. {message}");
    }

    /// <summary>
    /// Подсчет суммы чётных чисел в заданном диапазоне
    /// </summary>
    /// <param name="min">Нижняя граница диапазона</param>
    /// <param name="max">Верхняя граница диапазона</param>
    /// <returns>result</returns>
    private int SumEvens(int min, int max)
    {
        int result = 0;
        for (int number = min; number <= max; number++)
        {
            result = result + number;
        }
        return result;
    }
}