using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public List<BaseNodes> allNodes; // Drag all white circles here
    public GameObject winPanel;     // Drag The UI pop-up panel here
    public bool isGameOver { get; private set; } = false;

    private void Awake() => Instance = this;

    public void SwapPieces(ColoredPiece pieceA, ColoredPiece pieceB)
    {
        if (isGameOver) return;
        BaseNodes nodeA = pieceA.currentHomeNode;
        BaseNodes nodeB = pieceB.currentHomeNode;

        // Swap (code wise)
        nodeA.CurrentPiece = pieceB;
        nodeB.CurrentPiece = pieceA;
        pieceA.currentHomeNode = nodeB;
        pieceB.currentHomeNode = nodeA;

        // swap (visually using Dotween)
        pieceA.transform.DOMove(nodeB.transform.position, 0.3f);
        pieceB.transform.DOMove(nodeA.transform.position, 0.3f).OnComplete(CheckWin);
    }

    private void CheckWin()
    {
        // Check every white circle's connections
        foreach (BaseNodes node in allNodes)
        {
            foreach (BaseNodes neighbor in node.connectedNeighbors)
            {
                // If any connected circles have matching colors, we haven't won yet
                if (node.CurrentPiece.colorID == neighbor.CurrentPiece.colorID)
                    return;
            }
        }
        isGameOver = true;
        // If we get here, all connected colors are different (win)
        FindFirstObjectByType<WinPanelUI>().AnimateIn();
    }
}
