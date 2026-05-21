using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
public enum Scaling
{
    increase, decrease
}
public enum ScaleWhat
{
    Height, Width
}
[ExecuteInEditMode]
public class Gates : MonoBehaviour
{
    public Scaling scaling;
    public ScaleWhat scaleWhat;
    public int HowMuch;
    public GameObject WidthInc, WidthDec;
    public GameObject HeightInc, HeightDec;
    public GameObject GateBoard;
    public GameObject GateGlass;
    private MeshRenderer GateMesh;
    private MeshRenderer GateGlassMesh;
    public TextMeshProUGUI NumberDisplay;
    public Material BlueMaterials, RedMaterials, BlueGlassMaterials, RedGlassMaterials;
    public bool Movement;
    public float speed;
    public float pos;
    public Vector3 goingtopos;
    public void Start()
    {
        speed = Random.Range(1, 3);
        newpos();
    }
    public void Update()
    {
        if (Movement)
        {
            transform.position = Vector3.MoveTowards(transform.position,
               goingtopos, speed * Time.smoothDeltaTime);
            if (Vector3.Distance(transform.position, goingtopos) < 0.1f)
            {
                newpos();
            }
        }
        
    }
    public void newpos()
    {
        if (transform.position.x < 0)
        {
            pos = 1.2f;
        }
        else
        {
            pos = -1.2f;
        }
        goingtopos = new Vector3(pos, transform.position.y, transform.position.z);
    }
    public void Settingg()
    {
        WidthInc.SetActive(false);
        WidthDec.SetActive(false);
        HeightDec.SetActive(false);
        HeightInc.SetActive(false);
        GateGlassMesh = GateGlass.GetComponent<MeshRenderer>();
        GateMesh = GateBoard.GetComponent<MeshRenderer>();
        switch (scaling)
        {
            case Scaling.increase:
                GateMesh.material = BlueMaterials;
                GateGlassMesh.material = BlueGlassMaterials;
                NumberDisplay.text = "+" + HowMuch;
                switch (scaleWhat)
                {
                    case ScaleWhat.Height:
                        HeightInc.SetActive(true);
                        break;
                    case ScaleWhat.Width:
                        WidthInc.SetActive(true);
                        break;
                }
                break;
            case Scaling.decrease:
                GateMesh.material = RedMaterials;
                GateGlassMesh.material = RedGlassMaterials;
                NumberDisplay.text = "-" + HowMuch;
                switch (scaleWhat)
                {
                    case ScaleWhat.Height:
                        HeightDec.SetActive(true);
                        break;
                    case ScaleWhat.Width:
                        WidthDec.SetActive(true);
                        break;
                }
                break;
        }
    }

}
