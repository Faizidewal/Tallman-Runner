using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.SceneManagement;
public class ui : MonoBehaviour
{
    public static ui instance;
    public GameObject gamepanle, levelcomplete, levelfail;
    public void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        if(AdManager.instance)
        {
            AdManager.instance.loadInterstitial();
            AdManager.instance.showBannerAd();
        }
    }
    public void Update()
    {

    }
    public void Start()
    {
        gamepanle.SetActive(true);
        levelcomplete.SetActive(false);
        levelfail.SetActive(false);
    }
    public void nextlevel()
    {
        if (PlayerPrefs.GetInt("level") >= (SceneManager.sceneCountInBuildSettings) - 1)
        {
            PlayerPrefs.SetInt("level", PlayerPrefs.GetInt("level", 1) + 1);
            int i = Random.Range(1, (SceneManager.sceneCountInBuildSettings));
            PlayerPrefs.SetInt("THISLEVEL", i);
            SceneManager.LoadScene(i);
        }
        else
        {
            PlayerPrefs.SetInt("level", SceneManager.GetActiveScene().buildIndex + 1);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }
    public void restartlevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void skip()
    {

    }
    public IEnumerator DeclareWin()
    {
        yield return new WaitForSeconds(0.1f);
        if (Particaleffect.instance)
        {
            Particaleffect.instance.playpop();
        }
        if(AudioManager.instance)
        {
            AudioManager.instance.Play("Win");
        }
        yield return new WaitForSeconds(0.2f);
        levelwon();
    }
    public void levelwon()
    {
        gamepanle.SetActive(false);
        levelcomplete.SetActive(true);
        if (AdManager.instance)
        {
            AdManager.instance.showInterstitial();
        }
    }
    public void levelfailed()
    {
        gamepanle.SetActive(false);
        levelfail.SetActive(true);
        if (AdManager.instance)
        {
            AdManager.instance.showInterstitial();
        }
    }
}
