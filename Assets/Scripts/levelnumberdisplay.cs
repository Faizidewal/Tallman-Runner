using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class levelnumberdisplay : MonoBehaviour
{
    public TextMeshProUGUI levelnum1;
    void Start()
    {
        levelnum1 = GetComponent<TextMeshProUGUI>();
        levelnum1.text = "Level " + PlayerPrefs.GetInt("level", 1).ToString();
    }
}
