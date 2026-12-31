using Player.Data;
using Player.Save;
using Player.Save.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TestDataLoadingScript : MonoBehaviour
{
    public TMP_Text Text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayerSaveService.PlayerDataLoaded.AddListener(Gamer);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void Gamer(PlayerSaveData data)
    {
        Debug.Log("Yo");
        Text.text = $"Gamer Points: {data.GamerPoints}";
        PlayerSaveService.PlayerData.GamerPoints += 1;
        CloudSaveService.SaveData(PlayerSaveService.PlayerData);
    }
}
