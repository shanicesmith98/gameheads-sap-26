using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class ManagerScene : MonoBehaviour
{
    public string sceneName;


    public bool completedLevelOne;
    public bool completedLevelTwo;

    public bool Play = false;

    public string audioClip;

    PlayerInput PI;
    PlayerFear PF;

    public GameObject ControlsMenu;
    public GameObject PauseMenu;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Scene currentScene = SceneManager.GetActiveScene ();
        sceneName = currentScene.name;
        if(sceneName == "MainMenu")
        {
        ControlsMenu.gameObject.SetActive(false);
        }
        if(sceneName == "LevelOne" ||sceneName == "LevelTwo" ||sceneName == "LevelThree")
        {
        PauseMenu.gameObject.SetActive(false);
        }


        PI = FindFirstObjectByType<PlayerInput>();
        PF = FindFirstObjectByType<PlayerFear>();

         if(sceneName == "LevelThree" ||sceneName == "LevelTwo")
        {
            PF.DarkLevel = false;
        }
        else if(sceneName == "LevelOne")
        {
            PF.DarkLevel = true;
        }
    }
    // Update is called once per frame
    void Update()
    {

    }
    public void Continue()
    {
        if(sceneName == "LevelOne")
        {
            LevelTwo();
        }
        if(sceneName == "LevelTwo")
        {
            LevelThree();
        }
    }

      public void HubWorld()
    {         
        SceneManager.LoadSceneAsync(4);
    }
    public void SpaceShipStartButton()
    {
        StartCoroutine(Blastoff(3.5f));
    }
      private IEnumerator Blastoff(float time)
    {
        Play = true;
        yield return new WaitForSeconds(time);
        SceneManager.LoadSceneAsync(4);

    }

    public void LevelOne()
    {
        SceneManager.LoadSceneAsync(1);
        audioClip = "background_one";
    }
        public void LevelTwo()
    {
        SceneManager.LoadSceneAsync(2);
        audioClip = "background_two";
    }
        public void LevelThree()
    {
        SceneManager.LoadSceneAsync(3);
    }
    public void LevelFour()
    {
        SceneManager.LoadSceneAsync(5);
    }
     public void MainMenu()
    {
        SceneManager.LoadSceneAsync(0);
    }
    public void doExitGame() 
    {
    Application.Quit();
    Debug.Log("this person does NOT want to play our game");
    }
    public void ExitControls()
    {
        ControlsMenu.gameObject.SetActive(false);
    }
    public void OpenControls()
    {
        ControlsMenu.gameObject.SetActive(true);
    }
    public void OpenPauseMenu()
    {
        PauseMenu.gameObject.SetActive(true);
        PI.canMove = false;
        PI.PauseMeter = true;
    }
    public void ExitPauseMenu()
    {
        PauseMenu.gameObject.SetActive(false);
        PI.canMove = true;
        PI.PauseMeter = false;
    }
}