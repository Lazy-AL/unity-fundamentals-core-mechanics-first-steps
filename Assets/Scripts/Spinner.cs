using UnityEngine;

public class Spinner : MonoBehaviour
{
    float xValue = 0f;
    float zValue = 1;
    float yValue = 0;

    void Start()
    {
        
    }

    void Update()
    {
        transform.Rotate(xValue,zValue,yValue);
    }
}
