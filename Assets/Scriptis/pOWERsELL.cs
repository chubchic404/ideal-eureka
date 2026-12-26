using UnityEngine;

public class pOWERsELL : MonoBehaviour
{
    [SerializeField] private bool IsEnable = true;
    private void OnTriggerEnter(Collider other)
      {
            if (other.GetComponent<CharacterController>() != null && IsEnable)
            {
                gameObject.SetActive(false);
                count.Instanse.NewBattery();
            }
        }
      
}

