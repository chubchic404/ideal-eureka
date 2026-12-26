using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class count : MonoBehaviour
{
    public static count Instanse { get; set; }
    [SerializeField] private TMP_Text counter;
    private int battery = 0;

    private void Awake()
    {
        if (Instanse == null)
        {
            Instanse = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void UpdateText()
    {
        counter.text = battery + "/1";


    }

    public void NewBattery()
    {
        battery += 1;
        UpdateText();
    }
    

}


