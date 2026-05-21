using System.Collections;
using System.Collections.Generic;

using UnityEngine;
public class Botcontroller : MonoBehaviour
{
    public Animator Animator;
    public List<GameObject> Parts;
    public Vector3 startPos, endPos;
    public bool Movement;
    public float Size, Height;
    public float Speed;
    public float Offset, temp, much;
    public GameObject Spine, SpineHolder;
    public GameObject SpineRef;
    public GameObject MidPart;
    public GameObject Head;
    public Material BlueMaterials, RedMaterials;
    public Material BlueGlassMaterials, RedGlassMaterials;
    public static Botcontroller Instance;
    public bool Move;
    public bool Done;
    public bool Finalrun;
    private void Awake()
    {
        if (!Instance)
        {
            Instance = this;
        }
    }
    void Start()
    {
        Size = 0.05f;
        Height = MidPart.transform.localScale.y;
        Speed = 5;
        Move = true;
        Animator = GetComponent<Animator>();
        Animator.SetTrigger("Idle");
        StartCoroutine(Childing());
        Done = false;
    }
    void Update()
    {
        MidPart.transform.localScale = new Vector3(MidPart.transform.localScale.x, Height, MidPart.transform.localScale.z);
        if (Move)
        {
            Sizeing();
            if (Input.GetMouseButtonDown(0))
            {
                Animator.SetTrigger("Run");
                startPos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
                Movement = true;
            }
            if (Input.GetMouseButton(0))
            {
                transform.Translate(Vector3.forward * Speed * Time.deltaTime);
                if (Movement)
                {
                    endPos = Camera.main.ScreenToViewportPoint(Input.mousePosition);
                    Vector3 diff = endPos - startPos;
                    transform.position += new Vector3(diff.x, 0, 0) * 360 * Time.smoothDeltaTime;
                    transform.position = new Vector3(Mathf.Clamp(transform.position.x, -1.40f, 1.40f), transform.position.y, transform.position.z);
                    startPos = endPos;
                }
            }
            if (Input.GetMouseButtonUp(0))
            {
                Animator.SetTrigger("Idle");
            }
        }
        if (Finalrun)
        {
            Sizeing();
            transform.Translate(Vector3.forward * Speed * Time.deltaTime);
        }
    }
    public void Sizeing()
    {
        for (int i = 0; i < Parts.Count; i++)
        {
            GameObject A = Parts[i];
            A.transform.localScale = new Vector3(Size, A.transform.localScale.y, Size);
        }
    }
    IEnumerator Childing()
    {
        yield return new WaitForSeconds(0.1f);
        Spine.transform.parent = SpineHolder.transform;
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Gate")
        {
            Debug.Log("gates");
            Gates gate = other.gameObject.GetComponentInParent<Gates>();
            switch (gate.scaleWhat)
            {
                case ScaleWhat.Height:
                    switch (gate.scaling)
                    {
                        case Scaling.increase:
                            much = (Height / 100) * gate.HowMuch;
                            Height += much;
                            GrowSound();
                            break;
                        case Scaling.decrease:
                            much = (Height / 100) * gate.HowMuch;
                            Height -= much;
                            ShrinkSound();
                            break;
                    }
                    break;
                case ScaleWhat.Width:
                    switch (gate.scaling)
                    {
                        case Scaling.increase:
                            much = (Size / 100) * gate.HowMuch;
                            Size += much;
                            GrowSound();
                            break;
                        case Scaling.decrease:
                            much = (Size / 100) * gate.HowMuch;
                            if (much <= 0.001)
                            {
                                Size = 0;
                                DropTheHead();
                            }
                            else
                            {
                                Size -= much;
                            }
                            ShrinkSound();
                            break;
                    }
                    break;
            }
            Destroy(other.gameObject.transform.parent.gameObject);
        }
        if (other.gameObject.tag == "Blocks")
        {

            GameObject Block = other.gameObject;
            Block.tag = "Untagged";
            Block.AddComponent<Rigidbody>();
            Block.GetComponent<BoxCollider>().isTrigger = false;
            int ram = Random.Range(0, 2);
            if (ram == 0)
            {
                Block.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(-1, -0.5f), 0, 0) * 500, ForceMode.Force);
            }
            else
            {
                Block.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(0.5f, 1f), 0, 0) * 500, ForceMode.Force);
            }
            much = (Size / 100) * 50;
            if (much <= 0.001)
            {
                Size = 0;
                DropTheHead();
            }
            else
            {
                Size -= much;
            }
            much = (Height / 100) * 50;
            if (much <= 0.001)
            {
                Height = 0;
            }
            else
            {
                Height -= much;
            }
            ShrinkSound();
        }
        if (other.gameObject.tag == "Goal")
        {
            FinalRuning();
        }
        if (other.gameObject.tag == "Final")
        {
            lasthitted();
        }
    }
    public void DropTheHead()
    {
        Head.AddComponent<SphereCollider>();
        Head.AddComponent<Rigidbody>();
        Move = false;
        Finalrun = false;
        if (Done)
        {
            StartCoroutine(ui.instance.DeclareWin());
        }
        else
        {
            ui.instance.levelfailed();
        }
        Animator.SetTrigger("Idle");
    }
    public void GrowSound()
    {
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("Grow");
        }
    }
    public void ShrinkSound()
    {
        if (AudioManager.instance)
        {
            AudioManager.instance.Play("Shrink");
        }
    }

    public void FinalRuning()
    {
        Done = true;
        Move = false;
        transform.position = new Vector3(0, transform.position.y, transform.position.z);
        Finalrun = true;
        Animator.SetTrigger("Run");

    }
    public void lasthitted()
    {
        Move = false;
        Finalrun = false;
        Animator.SetTrigger("Idle");
        StartCoroutine(ui.instance.DeclareWin());
    }
}
