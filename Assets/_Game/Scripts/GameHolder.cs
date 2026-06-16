using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class GameHolder : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private TMP_InputField inputField;

    private int value = 0;

    private void Start()
    {
        value = UnityEngine.Random.Range(0, 999);
    }

    public void onCheckClicked()
    {
        if (inputField.text.Equals(value.ToString()))
        {
            text.text = "вы угадали!";
        }
        else if (Convert.ToInt32(inputField.text) > value)
        {
            text.text = "загаданное число меньше";
        }
        else if (Convert.ToInt32(inputField.text) < value)
        {
            text.text = "загаданное число больше";
        }
    }
}
