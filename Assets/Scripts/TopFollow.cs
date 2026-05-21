using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TopFollow : MonoBehaviour
{
    public GameObject player;
    Vector3 Offset, temp;
    void Start()                 
    {
        Offset = transform.position - player.transform.position;
    }
    void LateUpdate()
    {
        temp = player.transform.position + Offset;
        //temp = new Vector3(0, temp.y, temp.z);
        transform.position = Vector3.MoveTowards(transform.position, temp, 100 * Time.smoothDeltaTime);
    }
}
