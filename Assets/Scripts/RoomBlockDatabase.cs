using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

[CreateAssetMenu(fileName = "RoomBlocksDB", menuName = "Scriptable Objects/RoomBlocksDB")]
public class RoomBlockDatabase : SerializedScriptableObject
{
    [SerializeField] private Dictionary<RoomBlockType, List<GameObject>> _roomBlocksDB = new();

    public GameObject GetRandomBlock(RoomBlockType  type)
    {
        var roomBlock = _roomBlocksDB[type][Random.Range(0, _roomBlocksDB[type].Count)];
        return roomBlock;
    }
}
