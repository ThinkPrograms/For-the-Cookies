using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SavefileData
{
    public int highscore;
    public int ownedCookies;

    public SavefileData(GameController gc)
    {
        highscore = gc.highscore;
        ownedCookies = gc.ownedCookies;
    }
}

