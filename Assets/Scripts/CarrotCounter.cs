using UnityEngine;
using TMPro;

public class CarrotCollector : MonoBehaviour
{
    public TMP_Text counterText;

    private int carrots = 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Carrot"))
        {
            carrots++;
            counterText.text = "лнпйнбнй янапюмн: " + carrots;
                        
        }
    }
}