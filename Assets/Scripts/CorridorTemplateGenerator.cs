using System;
using System.Collections.Generic;
using UnityEngine;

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
                    var localDoorPos = RoomTemplateGenerator.GetLocalDoorPosition(currentRoom.roomTemplate.Length,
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
                        var localDoorPos = RoomTemplateGenerator.GetLocalDoorPosition(currentConnection.node.roomTemplate.Length,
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
                            } else if (i == roomInfo[j].cells.Length - 1)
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