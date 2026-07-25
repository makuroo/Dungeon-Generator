using System.Collections.Generic;
using UnityEngine;
using Utils;

[System.Serializable]
public struct RoomSize
{
    public int minValue;
    public int maxValue;

    public RoomSize(int minValue, int maxValue)
    {
        this.minValue = minValue;
        this.maxValue = maxValue;
    }
}

public class DungeonGenerator : MonoBehaviour
{
    private RoomTemplateGenerator _roomTemplateGenerator;
    [SerializeField] private RoomSize _width;
    [SerializeField] private RoomSize _length;
    [SerializeField] private int _layerCount;
    [SerializeField] private int _maxRoomPerLayer;
    [SerializeField] private RoomBlockDatabase _roomBlocksDB;
    private RoomInfo[] _room;
    private readonly float _roomBlockScale = 4f;
    private Dictionary<Direction, float> _yRotation = new()
    {
        { Direction.West, 180 } ,
        { Direction.East, 0 },
        { Direction.South, 90 },
        { Direction.North , 270}
    };
    private Grid _grid;

    private void BuildRoom()
    {
        ClearAll();
        Debug.Log("generate room");
        _roomTemplateGenerator ??= new RoomTemplateGenerator();
        _roomTemplateGenerator.SetupGenerator(_width, _length);
        _room = _roomTemplateGenerator.GenerateTemplate();
        PlaceRoomBlocks(_room);
    }
    
    public void BuildDungeon()
    {
        ClearAll();
        GenerateGrid();

        var layerlist = GenerateGraph();

        var index = 0;

        for (int i = 0; i < layerlist.Count; i++)
        {
            for (int j = 0; j < layerlist[i].roomNodes.Count; j++)
            {
                var node = layerlist[i].roomNodes[j];;
                var constructedRoom =  PlaceRoomBlocks(node.roomTemplate);
                constructedRoom.name = "Room" + index;
                
                constructedRoom.transform.parent = transform;
                
                //position parent right into grid center instead of default bottom left
                constructedRoom.transform.localPosition =
                    _grid.GetCellCenterWorldPosition(new Vector3(node.layerIndex, 0,node.index));
                node.worldPosition = constructedRoom.transform.position;
            }
        }
        
        List<RoomNode> nodes = new List<RoomNode>();
        for (int i = 0; i < layerlist.Count; i++)
        {
            for (int j = 0; j < layerlist[i].roomNodes.Count; j++)
            {
                nodes.Add(layerlist[i].roomNodes[j]);
            }
        }

        var corridorGenerator = new CorridorTemplateGenerator();
        var corridorGroups = corridorGenerator.GenerateTemplate(nodes);
        foreach (var corridorGroup in corridorGroups)
        {
            foreach (var r in corridorGroup.corridorsTemplates)
            {
                PlaceCorridorBlocks(r.corridorTemplate,r.parentPosition);
            }
        }
    }

    private GameObject PlaceRoomBlocks(RoomInfo[] room)
    {
        var parent = new GameObject("Room");
        parent.transform.SetParent(transform);
        var offset = new Vector3(-room.Length / 2, 0, -room[0].cells.Length / 2);
        for (int i = 0; i < room.Length; i++)
        {
            for (int j = 0; j < room[i].cells.Length; j++)
            {
                var blockInfo = room[i].cells[j];
                var roomBlock = _roomBlocksDB.GetRandomBlock(blockInfo.blockType);
                
                //this offset is to make the parent as center of room
                //#######
                //#     #
                //#  *  #   * is parent
                //#     #
                //#######
                // we use -room.Length/2 and -room[i].cells.Length as replacenment for width and height
                // we need to use negative because default 0,0 is in bottom left so in default parent is in bottom left
                // by moving the whole building block by - width/2 and - height/2 we create space on bottom and left side
                // of the parent whic mean both left right has the same width and top bottom has the same length
                
                var spawnedBlock = Instantiate(roomBlock,
                    (new Vector3(i, 0, j)+offset) * _roomBlockScale,
                    Quaternion.identity);
                spawnedBlock.name = $"Coord: {i} {j} Type: {blockInfo.blockType} Facing:{blockInfo.facing}";
                if (blockInfo.blockType == RoomBlockType.Pillar)
                {
                    var offsetX = i==0? 1 : -1;
                    var offsetZ = j==0? 1 : -1;
                    spawnedBlock.transform.position += new Vector3(offsetX,0,offsetZ) * _roomBlockScale/2;
                }
                
                switch (blockInfo.facing)
                {
                    case Direction.West:
                        spawnedBlock.transform.localPosition += new Vector3(0, 0f, _roomBlockScale/2);
                        break;
                    case Direction.South:
                        spawnedBlock.transform.localPosition += new Vector3(-_roomBlockScale/2, 0, 0);
                        break;
                    case Direction.East:
                        spawnedBlock.transform.localPosition += new Vector3(0, 0, -_roomBlockScale/2);
                        break;
                    case Direction.North:
                        spawnedBlock.transform.localPosition += new Vector3(_roomBlockScale/2, 0, 0);
                        break;
                }
                
                spawnedBlock.transform.SetParent(parent.transform);
                spawnedBlock.transform.localEulerAngles = _yRotation.TryGetValue(blockInfo.facing, out var yRotation)
                    ? new Vector3(0, yRotation, 0)
                    : Vector3.zero;
               // Debug.Log($"Coord: {i} {j} Block Type:{blockInfo.blockType} Rotation: {yRotation} Facing: {blockInfo.facing}", spawnedBlock);
            }
        }
        return parent;
    }
    
    private GameObject PlaceCorridorBlocks(RoomInfo[] corridor, Vector3 parentPosition)
    {
        var parent = new GameObject("Corridor");
        parent.transform.SetParent(transform);
        var offset = new Vector3();
        for (int i = 0; i < corridor.Length; i++)
        {
            for (int j = 0; j < corridor[i].cells.Length; j++)
            {
                var blockInfo = corridor[i].cells[j];
                var roomBlock = _roomBlocksDB.GetRandomBlock(blockInfo.blockType);
                
                //this offset is to make the parent as center of room
                //#######
                //#     #
                //#  *  #   * is parent
                //#     #
                //#######
                // we use -room.Length/2 and -room[i].cells.Length as replacenment for width and height
                // we need to use negative because default 0,0 is in bottom left so in default parent is in bottom left
                // by moving the whole building block by - width/2 and - height/2 we create space on bottom and left side
                // of the parent whic mean both left right has the same width and top bottom has the same length
                if (blockInfo.facing == Direction.West || blockInfo.facing == Direction.East)
                {
                    offset = new Vector3(_roomBlockScale/2,0, -_roomBlockScale);
                }else if (blockInfo.facing == Direction.South || blockInfo.facing == Direction.North)
                {
                    offset = new Vector3( -_roomBlockScale, 0, _roomBlockScale/2);
                }
                
                var spawnedBlock = Instantiate(roomBlock,
                    (new Vector3(i, 0, j) ) * _roomBlockScale,
                    Quaternion.identity);
                spawnedBlock.name = $"Coord: {i} {j} Type: {blockInfo.blockType} Facing:{blockInfo.facing}";
                if (blockInfo.blockType == RoomBlockType.Pillar)
                {
                    var offsetX = i==0? 1 : -1;
                    var offsetZ = j==0? 1 : -1;
                    spawnedBlock.transform.position += new Vector3(offsetX,0,offsetZ) * _roomBlockScale/2;
                }
                
                //spacing between room block
                switch (blockInfo.facing)
                {
                    case Direction.West:
                        spawnedBlock.transform.localPosition += new Vector3(0, 0f, _roomBlockScale/2);
                        break;
                    case Direction.South:
                        spawnedBlock.transform.localPosition += new Vector3(-_roomBlockScale/2, 0, 0);
                        break;
                    case Direction.East:
                        spawnedBlock.transform.localPosition += new Vector3(0, 0, -_roomBlockScale/2);
                        break;
                    case Direction.North:
                        spawnedBlock.transform.localPosition += new Vector3(_roomBlockScale/2, 0, 0);
                        break;
                }
                
                spawnedBlock.transform.SetParent(parent.transform);
                spawnedBlock.transform.localEulerAngles = _yRotation.TryGetValue(blockInfo.facing, out var yRotation)
                    ? new Vector3(0, yRotation, 0)
                    : Vector3.zero;
               // Debug.Log($"Coord: {i} {j} Block Type:{blockInfo.blockType} Rotation: {yRotation} Facing: {blockInfo.facing}", spawnedBlock);
            }
        }

        parent.transform.position = parentPosition + offset;
        return parent;
    }

    public List<LayerInfo> GenerateGraph()
    {
        var generator = new RoomGraphGenerator(_layerCount, _maxRoomPerLayer);
        return generator.GenerateRoomGraph();
    }
    
    public void GenerateGrid()
    {
        //Cellsize should always divisible by room block size else there will be gaps between corridor and target door
        _grid = new Grid(_layerCount, _maxRoomPerLayer, (int) _roomBlockScale * 10);
    }

    public void ClearAll()
    {
        transform.ClearChildren();
        _grid = null;
        var gridObject = GameObject.Find("Grid");
        DestroyImmediate(gridObject);
    }

    private void OnDrawGizmos()
    {
        // if(_room == null) return;
        // for (int i = 0; i < _room.Length; i++)
        // {
        //     for (int j = 0; j < _room[i].cells.Length; j++)
        //     {
        //         Gizmos.color = _room[i].cells[j].blockType switch
        //         {
        //             RoomBlockType.Wall => Color.red,
        //             RoomBlockType.Floor => Color.green,
        //             RoomBlockType.Pillar => Color.blue,
        //             RoomBlockType.Props => Color.coral,
        //             RoomBlockType.Door => Color.yellow,
        //         };
        //         Gizmos.DrawCube(Vector3.zero + new Vector3(i,0, j) * _roomBlockScale,Vector3.one * _roomBlockScale);
        //     }
        // }
    }
}