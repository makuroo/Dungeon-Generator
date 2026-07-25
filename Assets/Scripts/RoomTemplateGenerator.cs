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

[Serializable]
public struct RoomInfo
{
    public RoomBlockInfo[] cells;
}

public struct RoomBlockInfo
{
    public RoomBlockType blockType;
    public Direction facing;
}

[Serializable]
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
}