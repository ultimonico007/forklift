using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class ForkliftController : MonoBehaviour
{
    public float velocidad = 5f;
    Stack<Vector3> historial = new Stack<Vector3>();

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            historial.Push(transform.position);
            transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
            Debug.Log("se apreto W");
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            historial.Push(transform.position);
            transform.Translate(Vector3.back * velocidad * Time.deltaTime);
            Debug.Log("se apreto S");
        }

        if (Input.GetKeyDown(KeyCode.Z)) 
        {
            if (historial.Count > 0)
                transform.position = historial.Pop();
            Debug.Log("se apreto Z");
        }
    }
}