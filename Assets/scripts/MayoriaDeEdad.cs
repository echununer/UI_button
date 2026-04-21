using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class MayoriaDeEdad : MonoBehaviour
{

    public TMP_InputField imput_IngreseSuEdad;
    public TextMeshProUGUI Txt_Resultado;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowLegalAge()
    {

        Txt_Resultado.text = imput_IngreseSuEdad.text;
    }
}
