using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public enum RoomBlockType
{
    Wall,
    Floor,
    Pillar,
    Props,
    Door
}

public enum Direction {West, South, East, North, None}

[System.Serializable]
public struct RoomInfo
{
    public RoomBlockInfo[] cells;
}

public struct RoomBlockInfo
{
    public RoomBlockType blockType;
    public Direction facing;
}

[System.Serializable]
public class RoomTemplateGenerator
{
    private RoomSize _widthRange;
    private RoomSize _lengthRange;
    private int _width;
    private int _length;
    
    public void SetupGenerator(RoomSize width, RoomSize length)
    {
        _widthRange = width;
        _lengthRange = length;
        _width = Random.Range(width.minValue, width.maxValue + 1);
        _length = Random.Range(length.minValue, length.maxValue + 1);
        
        Debug.Log($"Width: {_width} Length: {_length}");
    }
    
    public RoomInfo[] GenerateTemplate(bool randomize = false)
    {

        if (randomize)
        {
            _width = Random.Range(_widthRange.minValue, _widthRange.maxValue + 1);
            _length = Random.Range(_lengthRange.minValue, _lengthRange.maxValue + 1);
        }
        
        var newRoom = new RoomInfo[_width];
        for (int row = 0; row < _width; row++)
        {
            newRoom[row].cells = new RoomBlockInfo[_length];
        }
        
//        Debug.Log($"Width: {_width} Length: {_length}");
        
        for (int i = 0; i < newRoom.Length; i++)
        {
            for (int j = 0; j < newRoom[i].cells.Length; j++)
            {
                var isCorner = i == 0 && j == 0 ||
                               i == 0 && j == newRoom[i].cells.Length - 1 ||
                               i == newRoom.Length - 1 && j == newRoom[i].cells.Length - 1 ||
                               i == newRoom.Length - 1 && j == 0;

                var isSouthSide =  i == newRoom.Length - 1;
                var isWestSide =  j == 0;
                var isNorthSide =  i == 0;
                var isEastSide = j == newRoom[i].cells.Length - 1;
                
                if (isCorner)
                {
                    newRoom[i].cells[j] = new RoomBlockInfo
                    {
                        blockType = RoomBlockType.Pillar,
                        facing = Direction.None
                    };
                } else if (isEastSide)
                {
                    newRoom[i].cells[j] = new RoomBlockInfo
                    {
                        blockType = RoomBlockType.Wall,
                        facing = Direction.East
                    };
                }else if (isWestSide)
                {
                    newRoom[i].cells[j] = new RoomBlockInfo
                    {
                        blockType = RoomBlockType.Wall,
                        facing = Direction.West
                    };
                }else if (isNorthSide)
                {
                    newRoom[i].cells[j] = new RoomBlockInfo
                    {
                        blockType = RoomBlockType.Wall,
                        facing = Direction.North
                    };
                }
                else if (isSouthSide)
                {
                    newRoom[i].cells[j] = new RoomBlockInfo
                    {
                        blockType = RoomBlockType.Wall,
                        facing = Direction.South
                    };
                }
                else
                {
                    newRoom[i].cells[j] = new RoomBlockInfo
                    {
                        blockType = RoomBlockType.Floor,
                        facing = Direction.None
                    };
                }
            }
        }
        
        return newRoom;
    }
    
    public Vector2Int AddDoor(RoomInfo[] template, Direction direction)
    {
        var slot = GetDoorSlot(template, direction);
        
        template[slot.x].cells[slot.y].blockType = RoomBlockType.Door;
        template[slot.x].cells[slot.y].facing = direction;

        return slot;
    }

    private Vector2Int GetDoorSlot(RoomInfo[] template,Direction direction)
    {
        var width = template.Length;
        var length = template[0].cells.Length;

        return direction switch
        {
            Direction.West => new Vector2Int(Mathf.FloorToInt(width / 2f), 0),
            Direction.South => new Vector2Int(width - 1, Mathf.FloorToInt(length / 2f)),
            Direction.East => new Vector2Int(Mathf.FloorToInt(width / 2f), length - 1),
            Direction.North => new Vector2Int(0, Mathf.FloorToInt(length / 2f)),
            _ => throw new ArgumentOutOfRangeException(nameof(direction), direction, null)
        };
    }
    
    public static Vector3 GetLocalDoorPosition(int width, int length, int i, int j, Direction facing, float roomBlockScale)
    {
        var offset = new Vector3(-width / 2, 0, -length / 2);
        var localPos = (new Vector3(i, 0, j) + offset) * roomBlockScale;

        switch (facing)
        {
            case Direction.West:  localPos += new Vector3(0, 0, roomBlockScale / 2); break;
            case Direction.South: localPos += new Vector3(-roomBlockScale / 2, 0, 0); break;
            case Direction.East:  localPos += new Vector3(0, 0, -roomBlockScale / 2); break;
            case Direction.North: localPos += new Vector3(roomBlockScale / 2, 0, 0); break;
        }

        return localPos;
    }

    [Serializable]

    public struct CorridorInfo
    {
        public RoomInfo[] corridorTemplate;
        public Vector3 parentPosition;

        public CorridorInfo(RoomInfo[] corridorTemplate, Vector3 parentPosition)
        {
            this.corridorTemplate = corridorTemplate;
            this.parentPosition = parentPosition;
        }
    }
    
    public struct CorridorGroup
    {
        public List<CorridorInfo> corridorsTemplates;
    }
    
    public class CorridorTemplateGenerator
    {
        public List<CorridorGroup> GenerateTemplate(List<RoomNode> roomNodes)
        {
            var corridors = new List<CorridorGroup>();
            var visited = new HashSet<(RoomNode,RoomNode)>();
            
            foreach (var currentRoom in roomNodes)
            {
                foreach (var currentConnection in currentRoom.connections)
                {
                    Debug.Log($"[{currentRoom.layerIndex} {currentRoom.index}] {currentRoom.connections.Count}");
                   
                    Debug.Log($"[{currentConnection.node.layerIndex} {currentConnection.node.index}] {currentConnection.node.connections.Count}");
                    
                    //get target connection to get neighbor room door
                    ConnectionInfo targetConnection = currentConnection.node.connections.Find(x=>x.node == currentRoom);
                    var corridorGroup = new CorridorGroup
                    {
                        corridorsTemplates = new List<CorridorInfo>()
                    };
                    
                    // if currentRoom,currentConnection combination pair is in hashset it means the corridor has been built, skip it.
                     if (visited.Contains((currentConnection.node, currentRoom)) || visited.Contains((currentRoom, currentConnection.node)))
                     {
                         continue;
                     }
                    
                    Vector3 currDoor = default;
                    Vector3 nextDoor = default;
                    //get curr door world pos
                    if (currentConnection.doorPosition != null)
                    {
                        var localDoorPos = GetLocalDoorPosition(currentRoom.roomTemplate.Length,
                            currentRoom.roomTemplate[0].cells.Length,
                            currentConnection.doorPosition.Value.x,
                            currentConnection.doorPosition.Value.y,
                            currentConnection.doorDirection,
                            4);
                       
                        currDoor = currentRoom.worldPosition + localDoorPos;
                        Debug.Log($"node world pos {currentRoom.worldPosition} local door pos{localDoorPos.ToString()}, current door pos {currDoor.ToString()}");
                    }
                    
                    //get neighbor door world pos
                    if (targetConnection.doorPosition != null)
                    {
                        if (currentConnection.doorPosition != null)
                        {
                            var localDoorPos = GetLocalDoorPosition(currentConnection.node.roomTemplate.Length,
                                currentConnection.node.roomTemplate[0].cells.Length,
                                targetConnection.doorPosition.Value.x,
                                targetConnection.doorPosition.Value.y,
                                targetConnection.doorDirection,
                                4);
                            
                            nextDoor = currentConnection.node.worldPosition + localDoorPos;
                            Debug.Log($"node world pos {currentConnection.node.worldPosition} local door pos{localDoorPos.ToString()}, next door pos {nextDoor.ToString()}");
                        }
                    }
                    
                    var distance = nextDoor - currDoor;
                   // Debug.Log($"{nextDoor} {currDoor} {Mathf.Approximately(nextDoor.x, currDoor.x)} {Mathf.Approximately(nextDoor.y, currDoor.y)}");
                    
                    //Debug.Log($"{Mathf.Approximately(nextDoor.x, currDoor.x) } {Mathf.Approximately(nextDoor.z, currDoor.z)}");
                    
                    //check for horizontal axis
                    if (Mathf.Approximately(nextDoor.x, currDoor.x))
                    {
                        //calculate corridor length
                        var length = (int) (Mathf.Abs(distance.z) / 4);
                        var roomInfo = new RoomInfo[3];
                        for (int i = 0; i < roomInfo.Length; i++)
                        {
                            roomInfo[i].cells = new RoomBlockInfo[length];
                        }

                        for (int i = 0; i < roomInfo.Length; i++)
                        {
                            for (int j = 0; j < roomInfo[i].cells.Length; j++)
                            {
                                Direction face;
                                if (i == 0)
                                {
                                    face = Direction.North;
                                    roomInfo[i].cells[j] = new RoomBlockInfo
                                    {
                                        blockType = RoomBlockType.Wall,
                                        facing = face
                                    };
                                }else if (i == roomInfo.Length - 1)
                                {
                                    face = Direction.South;
                                    roomInfo[i].cells[j] = new RoomBlockInfo
                                    {
                                        blockType = RoomBlockType.Wall,
                                        facing = face
                                    };
                                }
                                else
                                {
                                    roomInfo[i].cells[j] = new RoomBlockInfo
                                    {
                                        blockType = RoomBlockType.Floor,
                                        facing = Direction.None
                                    };
                                }
                            }
                        }

                        var corridorInfo = new CorridorInfo(roomInfo, currDoor);
                        corridorGroup.corridorsTemplates.Add(corridorInfo );
                        Debug.Log($"Add vertical corridors, width: {roomInfo.Length}, height: {roomInfo[0].cells.Length}, distance: {distance}");
                    }

                    //check against Vertical axis
                    if (Mathf.Approximately(nextDoor.z, currDoor.z))
                    {
                        //calculate corridor length
                        var width =(int) (Mathf.Abs(distance.x) / 4);
                        
                        var roomInfo = new RoomInfo[width];
                        for (int i = 0; i < roomInfo.Length; i++)
                        {
                            roomInfo[i].cells = new RoomBlockInfo[3];
                        }

                        for (int j = 0; j < roomInfo.Length; j++)
                        {
                            for (int i = 0; i < roomInfo[j].cells.Length; i++)
                            {
                                Direction face;
                                if (i == 0)
                                {
                                    
                                    face = Direction.West;
                                    roomInfo[j].cells[i] = new RoomBlockInfo
                                    {
                                        blockType = RoomBlockType.Wall,
                                        facing = face
                                    };
                                } else if (i == roomInfo[i].cells.Length - 1)
                                {
                                    face = Direction.East;
                                    roomInfo[j].cells[i] = new RoomBlockInfo
                                    {
                                        blockType = RoomBlockType.Wall,
                                        facing = face
                                    };
                                }
                                else
                                {
                                    roomInfo[j].cells[i] = new RoomBlockInfo
                                    {
                                        blockType = RoomBlockType.Floor,
                                        facing = Direction.None
                                    };
                                }
                            }
                        }
                        var corridorInfo = new CorridorInfo(roomInfo, currDoor);
                        corridorGroup.corridorsTemplates.Add(corridorInfo);
                        Debug.Log($"Add horizontal corridors, width: {roomInfo.Length}, height: {roomInfo[0].cells.Length}, distance: {distance}");
                    }
                    
                    if (corridorGroup.corridorsTemplates.Count != 0)
                    {
                        corridors.Add(corridorGroup);
                    }
                    
                    visited.Add((currentRoom, currentConnection.node));
                }
            }
            
            return corridors;
        }
    }
}