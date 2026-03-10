using UnityEngine;
using TMPro;

public class AgeCalculator : MonoBehaviour
{
    public TMP_InputField nameInput;
    public TMP_InputField yearInput;
    public TMP_Text resultText;

    void Start()
    {
        resultText.text = "";
    }

    public void CalculateAge()
    {
        string name = nameInput.text;
        int year = int.Parse(yearInput.text);
        int age = 2024 - year;

        resultText.text = name + " ir " + age + " gadus vecs!";
    }
}