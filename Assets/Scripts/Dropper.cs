using System;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class Dropper : MonoBehaviour
{
    [SerializeField] float timeToWait = 3f;

    MeshRenderer myMeshRenderer;
    Rigidbody myRigidBody;

     void Start()
    {
        myMeshRenderer = GetComponent<MeshRenderer>();
        myRigidBody = GetComponent<Rigidbody>();

        myMeshRenderer.enabled = false;
        myRigidBody.useGravity = false; 
    }

    // Update is called once per frame
    void Update()
    {
       if (Time.time > timeToWait)
        {
           myRigidBody.useGravity = true;
           myMeshRenderer.enabled = true;
        }
    }
}
