using System.IO;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance {get; private set;}


    void Awake()
    {
        Instance = this;
    }

    public void SaveInventory(Inventory inventory)
    {
        string json = JsonUtility.ToJson(inventory.Save());

        File.WriteAllText(Application.dataPath + "/saves/savefile.sav", json);
    }
    public void LoadInventory(Inventory inventory)
    {
        string json = File.ReadAllText(Application.dataPath + "/saves/savefile.sav");

        inventory.Load(JsonUtility.FromJson<Inventory.SaveObject>(json));
    }
}
