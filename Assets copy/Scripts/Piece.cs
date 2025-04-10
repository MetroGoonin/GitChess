using UnityEngine;

public class ChessPiece : MonoBehaviour
{
    public ChessPieceType type;
    public bool isPassantable = false;
    public int becamePassantable = 0;
    public bool hasMoved = false;
    public string color;
    public SpriteRenderer spriteRenderer;

    public void Init(ChessPieceType type, Sprite sprite, string color)
    {
        this.type = type;
        this.color = color;
        spriteRenderer.sprite = sprite;
         spriteRenderer.sortingOrder = 1;
    }
}

public enum ChessPieceType { Pawn, Rook, Knight, Bishop, Queen, King }
