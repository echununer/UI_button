using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UiBottonTest : MonoBehaviour
{
    public int num1;
    public int num2;
    public float resultado;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void suma()
    {
       resultado = num1 + num2;
        Debug.Log ("El resultado es " + resultado);
    }
}
