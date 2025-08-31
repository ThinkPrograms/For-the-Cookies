using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class GameController : MonoBehaviour
{
    public GameObject cookiePrefab;
    public List<GameObject> cookieList;
    public Transform leftCorner;
    public Transform rightCorner;

    public TMP_Text highscoreVisual;
    public int highscore;

    [Header("Owned Cookies")]
    public TMP_Text ownedCookieVisual;
    public int ownedCookies;

    [Header("Current Attempts Cookies")]
    public TMP_Text temporaryCookieVisual;
    public int temporaryCookies;

    public void Start()
    {
        LoadData();
    }

    public void GetRandomNum()
    {
        switch(Random.Range(1, 3))
        {
            case 1:
                Lost();
                break;
            case 2:
                Won();
                break;
            default:
                Debug.LogError("Something went wrong in random number generator");
                break;
        }
    }

    public void Fold()
    {
        if (temporaryCookies > highscore)
        {
            ModifyHighscore(temporaryCookies);
            SaveData();
        }

        DeleteCookies(); // Remove the cookie gameobjects
        ModifyOwnedCookies(ownedCookies + temporaryCookies); // Add the newly earned cookies to your owned cookies
        ResetTempCookies(); // Reset the temporary cookies

        Debug.Log("You have folded. Enjoy your cookies, if you got any!");

        SaveData();
    }

    #region Outcome Functions
    public void Won()
    {
        SpawnCookies(temporaryCookies);
        ModifyTempCookies(temporaryCookies * 2);

        Debug.Log("You earned cookies!" + " (" + temporaryCookies + ")");
    }

    public void Lost()
    {
        DeleteCookies(); // Remove the cookie gameobjects
        ResetTempCookies(); // Reset the temporary cookies textbox

        Debug.Log("You blew up!");
    }
    #endregion

    #region Save System
    public void SaveData()
    {
        HandleSaveFileData.SaveData(this);
    }

    public void LoadData()
    {
        SavefileData data = HandleSaveFileData.LoadPlayer();
        if (data == null)
        {
            SaveData();
            return;
        }

        ModifyHighscore(data.highscore);
        ModifyOwnedCookies(data.ownedCookies);
    }
    #endregion

    #region GameObject Related Functions
    public void SpawnCookies(int amount)
    {
        if (amount <= 0)
        {
            amount = 1;
        }

        for (int i = 0; i < amount; i++)
        {
            Vector3 randomPosition = new Vector3(
                Random.Range(leftCorner.position.x, rightCorner.position.x), 
                Random.Range(leftCorner.position.y, rightCorner.position.y), 
                Random.Range(leftCorner.position.z, rightCorner.position.z)
            );

            GameObject cookie = Instantiate(cookiePrefab, randomPosition, Quaternion.identity);
            cookie.transform.localScale = new Vector3(243f, 243f, 243f);
            cookieList.Add(cookie);
        }
    }

    public void DeleteCookies()
    {
        foreach (GameObject cookie in cookieList) {
            Destroy(cookie);
        }
        cookieList = new List<GameObject>();
    }
    #endregion

    #region Text Related Functions
    public void ModifyTempCookies(int amount)
    {
        if (temporaryCookies < 1)
        {
            temporaryCookies += 1;
        }
        else
        {
            temporaryCookies = amount;
        }
        temporaryCookieVisual.text = "Cookies: " + temporaryCookies.ToString();
    }

    public void ResetTempCookies()
    {
        temporaryCookies = 0;
        temporaryCookieVisual.text = "Cookies: " + temporaryCookies.ToString();
    }

    public void ModifyOwnedCookies(int amount)
    {
        ownedCookies = amount;
        ownedCookieVisual.text = "Owned Cookies: " + ownedCookies.ToString();
    }

    public void ModifyHighscore(int amount)
    {
        highscore = amount;
        highscoreVisual.text = "Highscore: " + highscore.ToString();
    }
    #endregion
}