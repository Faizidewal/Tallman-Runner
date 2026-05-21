using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class Joints : MonoBehaviour
{
    public GameObject joints;
    public float A;
    public float B;
    void Start()
    {
        A = joints.transform.localScale.x;
        B = transform.localScale.x;
    }
    void Update()
    {
        float X = (B / A) * joints.transform.localScale.x;
        transform.localScale = new Vector3(X,X,X);
    }
}
