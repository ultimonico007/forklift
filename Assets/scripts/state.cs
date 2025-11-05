using UnityEngine;

public class ForkliftState : MonoBehaviour
{
    string estado = "Idle"; 

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            estado = "Moviendo";
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            estado = "Levantando";
        }
        else
        {
            estado = "Idle";
        }

        Debug.Log("Estado actual: " + estado);
    }
}