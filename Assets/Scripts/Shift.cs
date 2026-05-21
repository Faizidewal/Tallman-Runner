using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[ExecuteInEditMode]
public class Shift : MonoBehaviour
{
    void Update()
    {
        GetComponent<Gates>().Settingg();
        GetComponent<Shift>().enabled = false;
    }
}
