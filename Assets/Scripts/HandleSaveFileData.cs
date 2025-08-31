using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class HandleSaveFileData
{
    public static void SaveData(GameController gc)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        string path = Application.persistentDataPath + "/SaveFile" + ".idk";
        FileStream stream = new FileStream(path, FileMode.Create);
        // Replaces PlayerData values with gameControllers values
        SavefileData data = new SavefileData(gc);

        formatter.Serialize(stream, data);
        stream.Close();
    }

    public static SavefileData LoadPlayer()
    {
        string path = Application.persistentDataPath + "/SaveFile" + ".idk";
        if (File.Exists(path))
        {
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream stream = new FileStream(path, FileMode.Open);

            SavefileData data = formatter.Deserialize(stream) as SavefileData;
            stream.Close();
            return data;
        }
        else
        {
            Debug.LogError("Save file not found in " + path);
            return null;
        }
    }
}