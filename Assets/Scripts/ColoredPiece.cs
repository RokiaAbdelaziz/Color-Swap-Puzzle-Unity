using UnityEngine;
using DG.Tweening; 

public class ColoredPiece : MonoBehaviour
{
    public string colorID; // for checking matched colors
    public BaseNodes currentHomeNode; // The white base circle this piece is on
    private Vector3 offset;

    private void OnMouseDown()
    {
        // freeze visual movement tracking when game is over
        if (LevelManager.Instance != null && LevelManager.Instance.isGameOver) return;

        // Calculate offset so the piece doesn't jump wildly when clicked
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - new Vector3(mousePos.x, mousePos.y, 0);
        gameObject.layer = LayerMask.NameToLayer("Dragging");
    }

    private void OnMouseDrag()
    {
        // freeze visual movement tracking when game is over
        if (LevelManager.Instance != null && LevelManager.Instance.isGameOver) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mousePos.x, mousePos.y, 0) + offset;
    }

    private void OnMouseUp()
    {
        
        Vector2 dropPosition = transform.position;

        // temporarily set this piece to Dragging layer so it ignores itself
        gameObject.layer = LayerMask.NameToLayer("Dragging");
        int defaultLayerMask = LayerMask.GetMask("Default");

        // 2D overlap check at the exact drop point
        Collider2D hitCollider = Physics2D.OverlapPoint(dropPosition, defaultLayerMask);

        // return the piece back to the Default layer for next turn
        gameObject.layer = LayerMask.NameToLayer("Default");

        if (hitCollider != null)
        {
            ColoredPiece targetToken = hitCollider.GetComponent<ColoredPiece>();

            // If we dropped it on a valid neighbor piece, swap
            if (targetToken != null && targetToken != this)
            {
                if (currentHomeNode.connectedNeighbors.Contains(targetToken.currentHomeNode))
                {
                    LevelManager.Instance.SwapPieces(this, targetToken);
                    return;
                }
            }
        }

        // Invalid drop destination(slide back to home node using DOTween)
        transform.DOMove(currentHomeNode.transform.position, 0.3f).SetEase(Ease.OutBack);
    }
}
