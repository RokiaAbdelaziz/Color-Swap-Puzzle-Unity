using System.Collections.Generic;
using UnityEngine;

public class BaseNodes : MonoBehaviour
{
    public List<BaseNodes> connectedNeighbors; // for neighbors
    public ColoredPiece CurrentPiece;           // for the colored piece currently here
}