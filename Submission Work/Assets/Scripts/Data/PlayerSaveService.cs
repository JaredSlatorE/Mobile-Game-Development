
using System.IO;
using Player.Data;
using Player.Save.Data;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace Player.Save
{
    
    public static class PlayerSaveService
    {
        public static PlayerSaveData PlayerData;
        public static UnityEvent<PlayerSaveData> PlayerDataLoaded = new UnityEvent<PlayerSaveData>();
        
    }
    

}