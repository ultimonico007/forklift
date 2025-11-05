using System.Collections.Generic;
using UnityEngine;

using UnityEngine;
using System.Collections.Generic;

public class BoxPool : MonoBehaviour
{
    public GameObject boxPrefab;
    public int cantidad = 5;
    List<GameObject> cajas = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < cantidad; i++)
        {
            GameObject nuevaCaja = Instantiate(boxPrefab);
            nuevaCaja.SetActive(false);
            cajas.Add(nuevaCaja);
        }
    }

    public GameObject ObtenerCaja(Vector3 pos)
    {
        foreach (GameObject caja in cajas)
        {
            if (!caja.activeInHierarchy)
            {
                caja.transform.position = pos;
                caja.SetActive(true);
                return caja;
            }
        }
        return null;
    }

    public void DevolverCaja(GameObject caja)
    {
        caja.SetActive(false);
    }
}