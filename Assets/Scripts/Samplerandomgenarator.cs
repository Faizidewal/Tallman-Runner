using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
[ExecuteInEditMode]
public class Samplerandomgenarator : MonoBehaviour
{
    public int HowManyGates;
    public List<GameObject> Gates;
    void Start()
    {
        
    }
    public void Update()
    {
        Levelmake();
    }
    public void Levelmake()
    {
      
        for (int i = 0; i < Gates.Count; i++)
        {
            Gates g = Gates[i].GetComponent<Gates>();
            int k = 0;
            int j = Random.Range(0, 2);
            if (j == 0)
            {
                g.scaling = Scaling.increase;
            }
            else if (j == 1)
            {
                g.scaling = Scaling.decrease;
            }
            j = Random.Range(0, 2);
            if (j == 0)
            {
                g.scaleWhat = ScaleWhat.Height;
            }
            else if (j == 1)
            {
                g.scaleWhat = ScaleWhat.Width;
            }
            k = Random.Range(20, 81);
            k = (int)((int)(k / 10)) * 10;
            g.HowMuch = k;
            GetComponent<Samplerandomgenarator>().enabled = false;
            g.Settingg();
        }
    }
}
