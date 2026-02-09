using Unity.VisualScripting;
using UnityEngine;

public class TriggerProj : MonoBehaviour
{
    [SerializeField] GameObject proj1;
    
    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            proj1.SetActive(true);
        }
    }
}
