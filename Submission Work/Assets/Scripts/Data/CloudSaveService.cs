using System;
using System.Collections.Generic;
using Player.Save;
using Player.Save.Data;
using Unity.Services.Authentication;
using Unity.Services.CloudSave;
using Unity.Services.Core;
using UnityEngine;

using CloudSave = Unity.Services.CloudSave;

namespace Player.Data
{
    //https://www.youtube.com/watch?v=fAsYVrGdfGI
    public static class CloudSaveService
    {
        [RuntimeInitializeOnLoadMethod]
        private static async void Setup()
        {
            await UnityServices.InitializeAsync();
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            LoadData();
        }

        public static async void CreateSaveData()
        {
            Dictionary<string,object> Data = new Dictionary<string, object>() {{"CoreData",new PlayerSaveData()}};
            await CloudSave.CloudSaveService.Instance.Data.Player.SaveAsync(Data);
        }

        public static async void SaveData(PlayerSaveData SaveData)
        {
            Dictionary<string,object> Data = new Dictionary<string, object>() {{"CoreData",SaveData}};
            await CloudSave.CloudSaveService.Instance.Data.Player.SaveAsync(Data);
        }
        public static async void LoadData()
        {
            Dictionary<string,CloudSave.Models.Item> DataList = await CloudSave.CloudSaveService.Instance.Data.Player.LoadAsync(new HashSet<string> {"CoreData"});

            if (DataList.TryGetValue("CoreData", out var Result))
            {
                Debug.Log("This is the value:" + Result.Value.GetAs<PlayerSaveData>()); //https://discussions.unity.com/t/error-when-try-get-player-data-from-cloud-save-unity-services-cloudsave-internal-http-jsonobject/310416
                PlayerSaveService.PlayerData = Result.Value.GetAs<PlayerSaveData>();
                PlayerSaveService.PlayerDataLoaded.Invoke(PlayerSaveService.PlayerData);
            }
            else //Create the data then load it again
            {
                CreateSaveData();
                LoadData();
                return;
            }
        }
    }
}
