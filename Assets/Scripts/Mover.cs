using System.Runtime.InteropServices;
using UnityEngine;

public class Mover : MonoBehaviour
{
   [SerializeField] float moveSpeed = 8f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         PrintInstructions();
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();        
    }

    void PrintInstructions()
    {
        Debug.Log("Welcome");
    }

    void MovePlayer()
    {
        float xValue = Input.GetAxis("Horizontal") * Time.deltaTime * moveSpeed, 
        zValue = Input.GetAxis("Vertical")* Time.deltaTime * moveSpeed,
        yValue = 0f;

        transform.Translate(xValue, yValue, zValue);
    }
    
}
