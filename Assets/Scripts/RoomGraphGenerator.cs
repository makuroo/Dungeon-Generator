using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public class RoomNode
{
    public int layerIndex;
    public int index;
    public Vector3 worldPosition;
    public RoomInfo[] roomTemplate;
    public List<ConnectionInfo> connections = new();

    public RoomNode(int layerIndex, int index)
    {
        this.index = index;
        this.layerIndex =  layerIndex;
    }
}

public class LayerInfo { public List<RoomNode> roomNodes = new(); }

public class ConnectionInfo
{
    public RoomNode node;
    public Direction doorDirection;
    public Vector2Int? doorPosition;

    public ConnectionInfo(RoomNode node, Direction doorDirection, Vector2Int? doorPosition)
    {
        this.node = node;
        this.doorDirection = doorDirection;
        this.doorPosition = doorPosition;
    }
}

public class RoomGraphGenerator
{
    private int _layerCount;
    private int _roomPerLayer;
    private List<LayerInfo>  _layers = new();
    private RoomTemplateGenerator _roomTemplateGenerator;

    public RoomGraphGenerator(int layerCount, int roomPerLayer)
    {
        _layerCount = layerCount;
        _roomPerLayer = roomPerLayer;
        _roomTemplateGenerator = new RoomTemplateGenerator();
        _roomTemplateGenerator.SetupGenerator(new RoomSize(5,10),new RoomSize(5,10));
    }

    public List<LayerInfo> GenerateRoomGraph()
    {
        _layers.Clear();
        //set node position and room template
        for (int i = 0; i < _layerCount; i++)
        {
            var currentLayerRoomCount = Random.Range(1, _roomPerLayer+1);
            var currLayer = new LayerInfo();
            for (int j = 0; j < currentLayerRoomCount; j++)
            {
                var node =  new RoomNode(i, j)
                {
                    roomTemplate = _roomTemplateGenerator.GenerateTemplate(true)
                };
                currLayer.roomNodes.Add(node);
                
                //for visualization
                // var go =  GameObject.CreatePrimitive(PrimitiveType.Cube);
                // go.name = $"Room Node {i} {j}";
                // go.transform.position = node.position;
                // go.transform.SetParent(parent.transform);
            }
            _layers.Add(currLayer);
        }
        
        //Add connection between layer
        var connectionData = new List<(RoomInfo[], ConnectionInfo)>();
        RoomNode currentRoomNode;
        for (int i = 0; i < _layers.Count; i++)
        {
            for (int j = 0; j < _layers[i].roomNodes.Count; j++)
            {
                if(i == 0) continue; ;
                if(j >= _layers[i-1].roomNodes.Count) continue;
                var parentNode = _layers[i-1].roomNodes[j];

                currentRoomNode = _layers[i].roomNodes[j];
                var parentConnectionInfo = new ConnectionInfo(currentRoomNode, Direction.None, null)
                {
                    doorDirection = Direction.South
                };
                parentNode.connections.Add(parentConnectionInfo);
                    
                var connectionInfo = new ConnectionInfo(parentNode, Direction.None, null)
                {
                    doorDirection = Direction.North
                };
                currentRoomNode.connections.Add(connectionInfo);
                
            }
        }
        
        //Add connection between sibling
        foreach (var t in _layers)
        {
            for (int j = 0; j < t.roomNodes.Count; j++)
            {
                if(j == t.roomNodes.Count - 1) continue;
                var siblingNode = t.roomNodes[j+1];
                currentRoomNode = t.roomNodes[j];
                var sibConn = new ConnectionInfo(currentRoomNode, Direction.None, null)
                {
                    doorDirection = Direction.West
                };
                siblingNode.connections.Add(sibConn);
                    
                var connection = new ConnectionInfo(siblingNode, Direction.None, null)
                {
                    doorDirection = Direction.East
                };
                currentRoomNode.connections.Add(connection);
            }
        }
        
        foreach (var t in _layers)
        {
            foreach (var t1 in t.roomNodes)
            {
                foreach (var connection in t1.connections)
                {
                    connectionData.Add((t1.roomTemplate, connection));
                }
            }
        }
        
        ApplyDoors(connectionData);
        
        return _layers;
    }

    //Possible broken if topology change (multi door in one side)
    private void ApplyDoors(List<(RoomInfo[], ConnectionInfo)> data)
    {
        foreach (var d in data)
        {
           var slot = _roomTemplateGenerator.AddDoor(d.Item1, d.Item2.doorDirection);
           d.Item2.doorPosition = slot;
        }
    }

    public List<LayerInfo> GetLayers()
    {
        return _layers;
    }

    public List<RoomNode> GetRoomNodes()
    {
        return GetLayers().SelectMany(l => l.roomNodes).ToList();
    }
}
