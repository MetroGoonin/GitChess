using UnityEngine;
using System.Collections.Generic;
public class PuzzleTile : MonoBehaviour
{
    public Canvas canvas;
    public Dictionary<PuzzleTile, List<PuzzleTile>> _wouldBeCheckTiles = new Dictionary<PuzzleTile, List<PuzzleTile>>();
    public Color _baseColor, _offsetColor;
    public SpriteRenderer _renderer;
    public SpriteRenderer _highlight;
    public SpriteRenderer _possibleMove;
    public SpriteRenderer _possibleAttack;
    public SpriteRenderer _possibleCastle;
    public SpriteRenderer _inCheck;
    public SpriteRenderer _checkmate;
    public ChessPiece currentPiece;
    public PuzzleSetup puzzleSetup;
    public bool canMove;
    private bool checkmate = false, check = false, taken = false, castle = false;
    public void Init(bool isOffset)
    {
        if (isOffset)
        {
            _renderer.color = _offsetColor;
        }
        else
        {
            _renderer.color = _baseColor;
        }
    }
    void OnMouseEnter()
    {
        if (!puzzleSetup.isPieceSelected)
            SetHighlight(true);
    }
    void OnMouseExit()
    {
        if (!puzzleSetup.isPieceSelected)
            SetHighlight(false);
    }
    void OnMouseDown()
    {
        if (_possibleCastle.enabled)
        {
            castle = true;
            foreach (var tile in puzzleSetup._tiles.Values)
            {
                tile._possibleCastle.enabled = false;
            }
            _possibleCastle.enabled = false;
            if (transform.position.x == 2)
            {
                Vector2 rookPosition = new Vector2(0, transform.position.y);
                Vector2 targetPosition = new Vector2(3, transform.position.y);
                if (puzzleSetup._tiles.TryGetValue(rookPosition, out PuzzleTile rookTile))
                {
                    if (puzzleSetup._tiles.TryGetValue(targetPosition, out PuzzleTile targetTile))
                    {
                        targetTile.SetPiece(rookTile.currentPiece);
                        rookTile.currentPiece.transform.position = targetPosition;
                        rookTile.ClearPiece();
                        canMove = false;
                    }
                }
            }
            else
            {
                Vector2 rookPosition = new Vector2(7, transform.position.y);
                Vector2 targetPosition = new Vector2(5, transform.position.y);
                if (puzzleSetup._tiles.TryGetValue(rookPosition, out PuzzleTile rookTile))
                {
                    if (puzzleSetup._tiles.TryGetValue(targetPosition, out PuzzleTile targetTile))
                    {
                        targetTile.SetPiece(rookTile.currentPiece);
                        rookTile.currentPiece.transform.position = targetPosition;
                        rookTile.ClearPiece();
                    }
                }
            }
            MovePiece();
        }
        else if (_possibleAttack.enabled) //if the tile is highlighted as a possible attack take the piece on the tile and move the selected piece to this tile
        {
            taken = true;
            if (currentPiece == null)
            {
                PuzzleTile highlightedTile = null;
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.IsHighlighted())
                    {
                        highlightedTile = tile;
                        break;
                    }
                }
                if (highlightedTile.currentPiece.color == "white")
                {
                    Vector2 vw = new Vector2(transform.position.x, transform.position.y - 1);
                    if (puzzleSetup._tiles.TryGetValue(vw, out PuzzleTile targetTile))
                    {
                        targetTile.currentPiece.gameObject.SetActive(false);
                        targetTile.ClearPiece();
                    }
                }
                else
                {
                    Vector2 vb = new Vector2(transform.position.x, transform.position.y + 1);
                    if (puzzleSetup._tiles.TryGetValue(vb, out PuzzleTile targetTile))
                    {
                        targetTile.currentPiece.gameObject.SetActive(false);
                        targetTile.ClearPiece();
                    }
                }
                MovePiece();
                _possibleAttack.enabled = false;
            }
            else
            {
                TakePiece();
                MovePiece();
            }
        }
        else if (_possibleMove.enabled) //if the tile is highlighted as a possible move move the highlighted piece to this tile
        {
            MovePiece();
        }
        else if (currentPiece != null && !puzzleSetup.isPieceSelected && ((currentPiece.color == "white" && puzzleSetup.turn % 2 == 0) || (currentPiece.color == "black" && puzzleSetup.turn % 2 == 1)) /*&& currentPiece.color == puzzleSetup.playerColor*/)//if the tile has a piece and no piece is selected
        {
            foreach (var tile in puzzleSetup._tiles.Values)
            {
                tile._possibleAttack.enabled = false;
                tile.SetHighlight(false);
                tile._possibleMove.enabled = false;
                tile._possibleCastle.enabled = false;
            }
            puzzleSetup.isPieceSelected = true;
            SetHighlight(true);
            Highlight(currentPiece, 1, this);
        }
        else if (puzzleSetup.isPieceSelected) //if a piece is selected
        {
            puzzleSetup.isPieceSelected = false;
            foreach (var tile in puzzleSetup._tiles.Values)  //clear all highlights
            {
                tile._possibleAttack.enabled = false;
                tile._possibleMove.enabled = false;
                tile._possibleCastle.enabled = false;
                tile.SetHighlight(false);
            }
            if (currentPiece != null && !puzzleSetup.isPieceSelected && ((currentPiece.color == "white" && puzzleSetup.turn % 2 == 0) || (currentPiece.color == "black" && puzzleSetup.turn % 2 == 1))) //if the tile has a piece and no piece is selected
            {
                puzzleSetup.isPieceSelected = true;
                SetHighlight(true);
                Highlight(currentPiece, 1, this);
            }
        }
    }
    void TakePiece()
    {
        currentPiece.gameObject.SetActive(false);
        _possibleAttack.enabled = false;
        taken = true;
    }

    void MovePiece()
    {
        puzzleSetup.turn++;
        foreach (var tile in puzzleSetup._tiles.Values)
            tile._inCheck.enabled = false;
        PuzzleTile highlightedTile = null, targetTile = null;
        foreach (var tile in puzzleSetup._tiles.Values)
        {
            if (tile.IsHighlighted())
            {
                highlightedTile = tile;
                break;
            }
        }

        highlightedTile.currentPiece.hasMoved = true;
        if (highlightedTile != null && highlightedTile.currentPiece != null)
        {
            if (highlightedTile.currentPiece.type == ChessPieceType.Pawn && Mathf.Abs(highlightedTile.transform.position.y - transform.position.y) == 2)
            {
                highlightedTile.currentPiece.isPassantable = true;
                highlightedTile.currentPiece.becamePassantable = puzzleSetup.turn;
            }
            else
            {
                highlightedTile.currentPiece.isPassantable = false;
            }
            Vector3 newPosition = transform.position;
            Vector2 newTilePosition = new Vector2(newPosition.x, newPosition.y);
            if (puzzleSetup._tiles.TryGetValue(newTilePosition, out targetTile))
            {
                // Debug.Log(targetTile.name);
                targetTile.SetPiece(highlightedTile.currentPiece);
                highlightedTile.currentPiece.transform.position = newPosition;
                highlightedTile.ClearPiece();
                puzzleSetup.isPieceSelected = false;
                highlightedTile.SetHighlight(false);
                SetHighlight(false);
                if (targetTile.currentPiece.type == ChessPieceType.Pawn && ((targetTile.currentPiece.color == "white" && targetTile.transform.position.y == 7) || (targetTile.currentPiece.color == "black" && targetTile.transform.position.y == 0)))
                {
                    targetTile.currentPiece.gameObject.SetActive(false);
                    if (targetTile.currentPiece.color == "white")
                    {
                        puzzleSetup.pawnChessPieceNew(new Vector2(targetTile.transform.position.x, targetTile.transform.position.y), 10, true);
                    }
                    else
                    {
                        puzzleSetup.pawnChessPieceNew(new Vector2(targetTile.transform.position.x, targetTile.transform.position.y), 4, false);
                    }
                }
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    tile._possibleMove.enabled = false;
                    tile._possibleAttack.enabled = false;
                    tile._possibleCastle.enabled = false;
                }
            }
            else
            {
                Debug.Log("No highlighted tile with a piece found.");
            }
        }
        canMove = false;
        if (puzzleSetup.turn % 2 == 0)
        {
            if (isInCheckWhite())
            {
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.currentPiece != null && tile.currentPiece.color == "white")
                    {
                        Highlight(tile.currentPiece, 2, tile);
                        if (canMove)
                        {
                            break;
                        }
                    }
                }
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.currentPiece != null && tile.currentPiece.type == ChessPieceType.King && tile.currentPiece.color == "white")
                    {
                        if (canMove)
                        {
                            tile._inCheck.enabled = true;
                            check = true;
                        }
                        else
                        {
                            tile._checkmate.enabled = true;
                            puzzleSetup.gameOver = true;
                            //     Debug.Log("Black wins by checkmate");
                            checkmate = true;
                        }

                        break;
                    }
                }
            }
            else
            {
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.currentPiece != null && tile.currentPiece.color == "white")
                    {
                        Highlight(tile.currentPiece, 2, tile);
                        if (canMove)
                        {
                            break;
                        }
                    }
                }
                if (!canMove)
                {
                    puzzleSetup.gameOver = true;
                    //   Debug.Log("Draw by stalemate");
                }
            }
        }
        else
        {
            if (isInCheckBlack())
            {
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.currentPiece != null && tile.currentPiece.color == "black")
                    {
                        Highlight(tile.currentPiece, 2, tile);
                        if (canMove)
                        {
                            break;
                        }
                    }
                }
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.currentPiece != null && tile.currentPiece.type == ChessPieceType.King && tile.currentPiece.color == "black")
                    {
                        if (canMove)
                        {
                            check = true;
                            tile._inCheck.enabled = true;
                        }
                        else
                        {
                            tile._checkmate.enabled = true;
                            puzzleSetup.gameOver = true;
                            //   Debug.Log("White wins by checkmate");
                            checkmate = true;
                        }
                        break;
                    }
                }
            }
            else
            {
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.currentPiece != null && tile.currentPiece.color == "black")
                    {
                        Highlight(tile.currentPiece, 2, tile);
                        if (canMove)
                        {
                            break;
                        }
                    }
                }
                if (!canMove)
                {
                    puzzleSetup.gameOver = true;
                    // Debug.Log("Draw by stalemate");
                }
            }
        }
        if (checkmate)
        {
            puzzleSetup.src.clip = puzzleSetup.checkmate;
        }
        else if (check)
        {
            puzzleSetup.src.clip = puzzleSetup.check;
        }
        else
        {
            if (taken)
            {
                if (currentPiece.color == "white")
                    puzzleSetup.src.clip = puzzleSetup.white_capture;
                else
                    puzzleSetup.src.clip = puzzleSetup.black_capture;
            }
            else
            {
                if (currentPiece.color == "white")
                {
                    if (currentPiece.type == ChessPieceType.Pawn)
                        puzzleSetup.src.clip = puzzleSetup.white_pawn;
                    else if (currentPiece.type == ChessPieceType.Queen)
                        puzzleSetup.src.clip = puzzleSetup.white_queen;
                    else
                        puzzleSetup.src.clip = puzzleSetup.white_piece;
                }
                else
                {
                    if (currentPiece.type == ChessPieceType.Pawn)
                        puzzleSetup.src.clip = puzzleSetup.black_pawn;
                    else if (currentPiece.type == ChessPieceType.Queen)
                        puzzleSetup.src.clip = puzzleSetup.black_queen;
                    else
                        puzzleSetup.src.clip = puzzleSetup.black_piece;
                }
            }
        }
        char[] move = new char[10];
        int ind = 0;
        if (targetTile.currentPiece != null)
            switch (targetTile.currentPiece.type)
            {
                case ChessPieceType.Pawn:
                    move[ind++] = (char)(targetTile.transform.position.x + 'a');
                    move[ind++] = (char)(targetTile.transform.position.y + '1');
                    break;
                case ChessPieceType.Rook:
                    move[ind++] = 'R';
                    break;
                case ChessPieceType.Knight:
                    move[ind++] = 'N';
                    break;
                case ChessPieceType.Bishop:
                    move[ind++] = 'B';
                    break;
                case ChessPieceType.Queen:
                    move[ind++] = 'Q';
                    break;
                case ChessPieceType.King:
                    move[ind++] = 'K';
                    break;
            }
        if (taken)
        {
            if (targetTile.currentPiece.type == ChessPieceType.Pawn)
            {
                for (int i = ind - 1; i >= 0; i--)
                    move[i + 2] = move[i];
                move[0] = (char)(highlightedTile.transform.position.x + 'a');
                move[1] = 'x';
                ind += 2;
            }
            else
            {
                move[ind++] = 'x';
            }
        }
        if (targetTile.currentPiece.type != ChessPieceType.Pawn)
        {
            move[ind++] = (char)(targetTile.transform.position.x + 'a');
            move[ind++] = (char)(targetTile.transform.position.y + '1');
        }
        if (castle)
        {
            ind = 0;
            if (targetTile.transform.position.x == 2)
            {
                move[ind++] = 'O';
                move[ind++] = '-';
                move[ind++] = 'O';
                move[ind++] = '-';
                move[ind++] = 'O';
            }
            else
            {
                move[ind++] = 'O';
                move[ind++] = '-';
                move[ind++] = 'O';
            }
        }
        if (check)
        {
            move[ind] = '+';
        }
        if (checkmate)
        {
            move[ind] = '#';
        }
        // Debug.Log(moveString);
        puzzleSetup.newMove(move);
        if (puzzleSetup.gameOver)
        {
            // puzzleSetup.ClearMoves();
            // puzzleSetup.fenotype.getFEN(puzzleSetup.index);
            //puzzleSetup.SetupChessPieces();
            // puzzleSetup.gameOver = false;
        }
        puzzleSetup.src.Play();
        checkmate = false;
        check = false;
        taken = false;
        castle = false;
       //  EnemyMove();
    }
    void EnemyMove()
    {
        char[] move = new char[10];
        int ind = 0;
        while (puzzleSetup.moves[puzzleSetup.outer,ind] != '\0')
        {
             move[ind] = puzzleSetup.moves[puzzleSetup.outer,ind];
             ind++;
        } 
        if (move[0] >= 'A' && move[0] <= 'Z')// not a pawn
        {
            //castle logic
            int moveRow, moveCol;
            bool isCheck = false, isCheckmate = false, isTake = false;
            if (move[1] == 'x')
            {
                isTake = true;
                moveRow = move[2] - 'a';
                moveCol = move[3] - '1';
                if (move[4] == '#')
                {
                    isCheckmate = true;
                }
                else if (move[4] == '+')
                {
                    isCheck = true;
                }
            }
            else
            {
                moveRow = move[1] - 'a';
                moveCol = move[2] - '1';
                if (move[3] == '#')
                {
                    isCheckmate = true;
                }
                else if (move[3] == '+')
                {
                    isCheck = true;
                }
            }
            Debug.Log("Move: " + move[0] + " " + moveRow + " " + moveCol);
            if (move[0] == 'R')
            {
                foreach (var tile in puzzleSetup._tiles.Values)
                {
                    if (tile.currentPiece != null && tile.currentPiece.type == ChessPieceType.Rook && tile.currentPiece.color != puzzleSetup.playerColor)
                    {
                           Debug.Log("found rook at " + tile.transform.position);
                      if (tile.transform.position.x == 1f*moveCol || tile.transform.position.y == 1f * moveRow)
                        {
                            if (isTake)
                            {
                                tile.currentPiece.gameObject.SetActive(false);
                                tile.ClearPiece();
                                 tile.currentPiece.transform.position = new Vector3(moveCol, moveRow, 0);
                                tile.SetPiece(tile.currentPiece);
                            }
                            else
                            {
                                tile.currentPiece.transform.position = new Vector3(moveCol, moveRow, 0);
                                tile.SetPiece(tile.currentPiece);
                            }
                             puzzleSetup.newMove(move);
                             break;
                        }
                    }
                }
            }
            else if (move[0] == 'N')
                move[0] = 'n';
            else if (move[0] == 'B')
                move[0] = 'b';
            else if (move[0] == 'Q')
                move[0] = 'q';
            else if (move[0] == 'K')
                move[0] = 'k';
        }
        puzzleSetup.src.Play();
        checkmate = false;
        check = false;
        taken = false;
        castle = false;
        puzzleSetup.turn++;
    }
    void Highlight(ChessPiece piece, int mode, PuzzleTile modetile)
    {
        // boardSetup.src.clip = boardSetup.select;
        // boardSetup.src.Play();
        if (piece != null)
        {
            Vector3 newPosition = modetile.transform.position;
            Vector3 newPosition2 = modetile.transform.position;
            Vector2 leftup = new Vector2(modetile.transform.position.x - 1, modetile.transform.position.y + 1);
            Vector2 rightup = new Vector2(modetile.transform.position.x + 1, modetile.transform.position.y + 1);
            Vector2 leftdown = new Vector2(modetile.transform.position.x - 1, modetile.transform.position.y - 1);
            Vector2 rightdown = new Vector2(modetile.transform.position.x + 1, modetile.transform.position.y - 1);
            Vector2 right = new Vector2(modetile.transform.position.x + 1, modetile.transform.position.y);
            Vector2 left = new Vector2(modetile.transform.position.x - 1, modetile.transform.position.y);
            switch (piece.type)
            {
                case ChessPieceType.Pawn:
                    if (piece.color == "white")
                    {
                        if (puzzleSetup._tiles.TryGetValue(leftup, out PuzzleTile targetTile3))
                        {
                            if (targetTile3.currentPiece != null && targetTile3.currentPiece.color != piece.color && !checkCheck(modetile, targetTile3))
                            {
                                if (mode == 1)
                                    targetTile3._possibleAttack.enabled = true;
                                else
                                {
                                    canMove = true;
                                    break;
                                }
                            }
                        }
                        if (puzzleSetup._tiles.TryGetValue(rightup, out PuzzleTile targetTile4))
                        {
                            if (targetTile4.currentPiece != null && targetTile4.currentPiece.color != piece.color && !checkCheck(modetile, targetTile4))
                            {
                                if (mode == 1)
                                    targetTile4._possibleAttack.enabled = true;
                                else
                                {
                                    canMove = true;
                                    break;
                                }
                            }
                        }
                        if (modetile.transform.position.y == 1)
                        {
                            newPosition = new Vector3(modetile.transform.position.x, modetile.transform.position.y + 1, modetile.transform.position.z);
                            newPosition2 = new Vector3(modetile.transform.position.x, modetile.transform.position.y + 2, modetile.transform.position.z);
                        }
                        else
                        {
                            newPosition = new Vector3(modetile.transform.position.x, modetile.transform.position.y + 1, modetile.transform.position.z);
                        }
                    }
                    else
                    {
                        if (puzzleSetup._tiles.TryGetValue(leftdown, out PuzzleTile targetTile3))
                        {
                            if (targetTile3.currentPiece != null && targetTile3.currentPiece.color != piece.color && !checkCheck(modetile, targetTile3))
                            {
                                if (mode == 1)
                                    targetTile3._possibleAttack.enabled = true;
                                else
                                {
                                    canMove = true;
                                    break;
                                }
                            }
                        }
                        if (puzzleSetup._tiles.TryGetValue(rightdown, out PuzzleTile targetTile4))
                        {
                            if (targetTile4.currentPiece != null && targetTile4.currentPiece.color != piece.color && !checkCheck(modetile, targetTile4))
                            {
                                if (mode == 1)
                                    targetTile4._possibleAttack.enabled = true;
                                else
                                {
                                    canMove = true;
                                    break;
                                }
                            }
                        }
                        if (modetile.transform.position.y == 6)
                        {
                            newPosition2 = new Vector3(modetile.transform.position.x, modetile.transform.position.y - 2, modetile.transform.position.z);
                            newPosition = new Vector3(modetile.transform.position.x, modetile.transform.position.y - 1, modetile.transform.position.z);
                        }
                        else
                        {
                            newPosition = new Vector3(modetile.transform.position.x, modetile.transform.position.y - 1, modetile.transform.position.z);
                        }
                    }
                    if (puzzleSetup._tiles.TryGetValue(left, out PuzzleTile targetTile5))
                    {
                        if (targetTile5.currentPiece != null && targetTile5.currentPiece.color != piece.color && targetTile5.currentPiece.isPassantable && targetTile5.currentPiece.becamePassantable == puzzleSetup.turn)
                        {
                            if (piece.color == "white")
                            {
                                if (puzzleSetup._tiles.TryGetValue(leftup, out PuzzleTile targetTile7) && !checkCheck(modetile, targetTile7))
                                {
                                    if (mode == 1)
                                        targetTile7._possibleAttack.enabled = true;
                                    else
                                    {
                                        canMove = true;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (puzzleSetup._tiles.TryGetValue(leftdown, out PuzzleTile targetTile7) && !checkCheck(modetile, targetTile7))
                                {
                                    if (mode == 1)
                                        targetTile7._possibleAttack.enabled = true;
                                    else
                                    {
                                        canMove = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    if (puzzleSetup._tiles.TryGetValue(right, out PuzzleTile targetTile6))
                    {
                        if (targetTile6.currentPiece != null && targetTile6.currentPiece.color != piece.color && targetTile6.currentPiece.isPassantable && targetTile6.currentPiece.becamePassantable == puzzleSetup.turn)
                        {
                            if (piece.color == "white")
                            {
                                if (puzzleSetup._tiles.TryGetValue(rightup, out PuzzleTile targetTile8) && !checkCheck(modetile, targetTile8))
                                {
                                    if (mode == 1)
                                        targetTile8._possibleAttack.enabled = true;
                                    else
                                    {
                                        canMove = true;
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (puzzleSetup._tiles.TryGetValue(rightdown, out PuzzleTile targetTile8) && !checkCheck(modetile, targetTile8))
                                {
                                    if (mode == 1)
                                        targetTile8._possibleAttack.enabled = true;
                                    else
                                    {
                                        canMove = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    Vector2 newTilePosition = new Vector2(newPosition.x, newPosition.y);
                    if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                    {
                        if (targetTile.currentPiece == null)
                        {
                            if (!checkCheck(modetile, targetTile))
                            {
                                if (mode == 1)
                                    targetTile._possibleMove.enabled = true;
                                else
                                {
                                    canMove = true;
                                    break;
                                }
                            }
                            if (piece.color == "white" && modetile.transform.position.y == 1)
                            {
                                Vector2 newTilePosition2 = new Vector2(newPosition2.x, newPosition2.y);
                                if (puzzleSetup._tiles.TryGetValue(newTilePosition2, out PuzzleTile targetTile2))
                                {
                                    if (targetTile2.currentPiece == null && !checkCheck(modetile, targetTile2))
                                    {
                                        if (mode == 1)
                                            targetTile2._possibleMove.enabled = true;
                                        else
                                        {
                                            canMove = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            else if (piece.color == "black" && modetile.transform.position.y == 6)
                            {
                                Vector2 newTilePosition2 = new Vector2(newPosition2.x, newPosition2.y);
                                if (puzzleSetup._tiles.TryGetValue(newTilePosition2, out PuzzleTile targetTile2))
                                {
                                    if (targetTile2.currentPiece == null && !checkCheck(modetile, targetTile2))
                                    {
                                        if (mode == 1)
                                            targetTile2._possibleMove.enabled = true;
                                        else
                                        {
                                            canMove = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    break;
                case ChessPieceType.Rook:
                    LinearMovement(piece, 7, false, mode, modetile);
                    break;
                case ChessPieceType.Knight:
                    KnightMovement(piece, false, mode, modetile);
                    break;
                case ChessPieceType.Bishop:
                    DiagonalMovement(piece, 7, false, mode, modetile);
                    break;
                case ChessPieceType.Queen:
                    LinearMovement(piece, 7, false, mode, modetile);
                    DiagonalMovement(piece, 7, false, mode, modetile);
                    break;
                case ChessPieceType.King:
                    CastleMovement(piece, false, mode, modetile);
                    LinearMovement(piece, 1, false, mode, modetile);
                    DiagonalMovement(piece, 1, false, mode, modetile);
                    break;
                default:
                    Debug.Log("Unknown piece type");
                    break;
            }
        }
    }
    bool checkCheck(PuzzleTile current, PuzzleTile target)
    {
        ChessPiece originalTargetPiece = target.currentPiece;
        target.SetPiece(current.currentPiece);
        current.ClearPiece();

        bool isInCheck = false;
        if (target.currentPiece.color == "black")
        {
            isInCheck = isInCheckBlack();
        }
        else if (target.currentPiece.color == "white")
        {
            isInCheck = isInCheckWhite();
        }

        // Restore the original pieces
        current.SetPiece(target.currentPiece);
        target.SetPiece(originalTargetPiece);
        return isInCheck;
    }
    void CastleMovement(ChessPiece piece, bool check, int mode, PuzzleTile modetile)
    {
        if (!piece.hasMoved && !_inCheck.enabled)
        {
            foreach (var tile in puzzleSetup._tiles.Values)
            {
                if (tile.currentPiece != null && tile.currentPiece.type == ChessPieceType.Rook && tile.currentPiece.color == piece.color && !tile.currentPiece.hasMoved)
                {
                    if (tile.transform.position.y == modetile.transform.position.y) // Ensure the rook is on the same row
                    {
                        if (tile.transform.position.x < modetile.transform.position.x) // Queenside castling
                        {
                            bool canCastle = true;
                            for (float i = modetile.transform.position.x - 1; i > tile.transform.position.x; i--)
                            {
                                Vector2 newTilePosition = new Vector2(i, modetile.transform.position.y);
                                if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                                {
                                    if (targetTile.currentPiece != null)
                                    {
                                        canCastle = false;
                                        break;
                                    }
                                }
                            }
                            if (canCastle)
                            {
                                Vector2 newTilePosition = new Vector2(modetile.transform.position.x - 2, modetile.transform.position.y);
                                if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                                    if (targetTile.currentPiece == null && !checkCheck(modetile, targetTile))
                                    {
                                        if (mode == 1)
                                            targetTile._possibleCastle.enabled = true;
                                        else
                                        {
                                            canMove = true;
                                            break;
                                        }
                                    }
                            }
                        }
                        else // Kingside castling
                        {
                            bool canCastle = true;
                            for (float i = modetile.transform.position.x + 1; i < tile.transform.position.x; i++)
                            {
                                Vector2 newTilePosition = new Vector2(i, modetile.transform.position.y);
                                if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                                {
                                    if (targetTile.currentPiece != null)
                                    {
                                        canCastle = false;
                                        break;
                                    }
                                }
                            }
                            if (canCastle)
                            {
                                Vector2 newTilePosition = new Vector2(modetile.transform.position.x + 2, modetile.transform.position.y);
                                if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                                {
                                    if (targetTile.currentPiece == null && !checkCheck(modetile, targetTile))
                                    {
                                        if (mode == 1)
                                            targetTile._possibleCastle.enabled = true;
                                        else
                                        {
                                            canMove = true;
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
            }
        }
    }

    void LinearMovement(ChessPiece piece, int maxSteps, bool check, int mode, PuzzleTile modetile)
    {
        int[] x = { 1, 0, -1, 0 };
        int[] y = { 0, 1, 0, -1 };
        for (int i = 0; i <= 3; i++)
        {
            for (int k = 1; k <= maxSteps; k++)
            {
                Vector3 newPosition = new Vector3(modetile.transform.position.x + x[i] * k, modetile.transform.position.y + y[i] * k, modetile.transform.position.z);
                Vector2 newTilePosition = new Vector2(newPosition.x, newPosition.y);
                if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                {
                    if (targetTile.currentPiece == null && !checkCheck(modetile, targetTile))
                    {
                        if (mode == 1)
                            targetTile._possibleMove.enabled = true;
                        else
                        {
                            canMove = true;
                            break;
                        }
                    }
                    else if (modetile.currentPiece != null)
                    {
                        if (targetTile.currentPiece != null && modetile.currentPiece.color != targetTile.currentPiece.color && !checkCheck(modetile, targetTile))
                        {
                            if (mode == 1)
                                targetTile._possibleAttack.enabled = true;
                            else
                            {
                                canMove = true;
                                break;
                            }
                            break;
                        }
                        else if (targetTile.currentPiece != null)
                        {
                            break;
                        }
                    }
                    else if (targetTile.currentPiece != null)
                    {
                        break;
                    }
                }
            }
        }
    }
    void DiagonalMovement(ChessPiece piece, int maxSteps, bool check, int mode, PuzzleTile modetile)
    {
        int[] x = { 1, 1, -1, -1 };
        int[] y = { 1, -1, 1, -1 };
        for (int i = 0; i <= 3; i++)
        {
            for (int k = 1; k <= maxSteps; k++)
            {
                Vector3 newPosition = new Vector3(modetile.transform.position.x + x[i] * k, modetile.transform.position.y + y[i] * k, modetile.transform.position.z);
                Vector2 newTilePosition = new Vector2(newPosition.x, newPosition.y);
                if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                {
                    if (targetTile.currentPiece == null && !checkCheck(modetile, targetTile))
                    {
                        if (mode == 1)
                            targetTile._possibleMove.enabled = true;
                        else
                        {
                            canMove = true;
                            break;
                        }
                    }
                    else if (targetTile.currentPiece != null && modetile.currentPiece.color != targetTile.currentPiece.color && !checkCheck(modetile, targetTile))
                    {
                        if (mode == 1)
                            targetTile._possibleAttack.enabled = true;
                        else
                        {
                            canMove = true;
                            break;
                        }
                        break;
                    }
                    else if (targetTile.currentPiece != null)
                    {
                        break;
                    }
                }
            }
        }
    }
    void KnightMovement(ChessPiece piece, bool check, int mode, PuzzleTile modetile)
    {
        int[] x = { 2, 1, -1, -2, -2, -1, 1, 2 };
        int[] y = { 1, 2, 2, 1, -1, -2, -2, -1 };
        for (int i = 0; i <= 7; i++)
        {
            Vector3 newPosition = new Vector3(modetile.transform.position.x + x[i], modetile.transform.position.y + y[i], modetile.transform.position.z);
            Vector2 newTilePosition = new Vector2(newPosition.x, newPosition.y);
            if (newTilePosition.x < 8 && newTilePosition.x >= 0 && newTilePosition.y >= 0 && newTilePosition.y < 8)
            {
                if (puzzleSetup._tiles.TryGetValue(newTilePosition, out PuzzleTile targetTile))
                {
                    if (targetTile.currentPiece == null && !checkCheck(modetile, targetTile))
                    {
                        if (mode == 1)
                            targetTile._possibleMove.enabled = true;
                        else
                        {
                            canMove = true;
                            break;
                        }
                    }
                    else if (targetTile.currentPiece != null && modetile.currentPiece.color != targetTile.currentPiece.color && !checkCheck(modetile, targetTile))
                    {
                        if (mode == 1)
                            targetTile._possibleAttack.enabled = true;
                        else
                        {
                            canMove = true;
                            break;
                        }
                    }
                }
            }
        }
    }
    bool isInCheckWhite()
    {
        Vector2 kingPosition = new Vector2();
        List<PuzzleTile> OppTiles = new List<PuzzleTile>();
        foreach (var tile in puzzleSetup._tiles.Values)
        {

            if (tile.currentPiece != null)
            {
                if (tile.currentPiece.color == "black")
                    OppTiles.Add(tile);
                else if (tile.currentPiece.type == ChessPieceType.King && tile.currentPiece.color == "white")
                {
                    kingPosition = new Vector2(tile.transform.position.x, tile.transform.position.y);
                }
            }
        }
        foreach (var Opp in OppTiles)
        {
            Vector2 piecePos = new Vector2(Opp.transform.position.x, Opp.transform.position.y);
            if (searchForKingTile(Opp.currentPiece, kingPosition, piecePos))
            {
                return true;
            }
        }
        return false;
    }
    bool isInCheckBlack()
    {
        Vector2 kingPosition = new Vector2();
        List<PuzzleTile> OppTiles = new List<PuzzleTile>();
        foreach (var tile in puzzleSetup._tiles.Values)
        {
            if (tile.currentPiece != null)
            {
                if (tile.currentPiece.color == "white")
                    OppTiles.Add(tile);
                else if (tile.currentPiece.type == ChessPieceType.King && tile.currentPiece.color == "black")
                {
                    kingPosition = new Vector2(tile.transform.position.x, tile.transform.position.y);
                }
            }
        }
        foreach (var Opp in OppTiles)
        {
            Vector2 piecePos = new Vector2(Opp.transform.position.x, Opp.transform.position.y);
            if (searchForKingTile(Opp.currentPiece, kingPosition, piecePos))
            {
                return true;
            }
        }
        return false;
    }
    bool searchForKingTile(ChessPiece piece, Vector2 kingPosition, Vector2 piecePos)
    {
        switch (piece.type)
        {
            case ChessPieceType.Rook:
                if (piecePos.x == kingPosition.x)
                {
                    if (UpDownSearch(piecePos.x, piecePos.y, kingPosition.y))
                        return true;
                }
                else if (piecePos.y == kingPosition.y)
                {
                    if (LeftRightSearch(piecePos.x, piecePos.y, kingPosition.x))
                        return true;
                }
                break;
            case ChessPieceType.Knight:
                if (Mathf.Abs(piecePos.x - kingPosition.x) == 2 && Mathf.Abs(piecePos.y - kingPosition.y) == 1)
                {
                    return true;
                }
                if (Mathf.Abs(piecePos.x - kingPosition.x) == 1 && Mathf.Abs(piecePos.y - kingPosition.y) == 2)
                {
                    return true;
                }
                break;
            case ChessPieceType.Bishop:
                if (Mathf.Abs(piecePos.x - kingPosition.x) == Mathf.Abs(piecePos.y - kingPosition.y))
                {
                    if (DiagonalSearch(piecePos, kingPosition))
                        return true;
                }
                break;
            case ChessPieceType.Queen:
                if (piecePos.x == kingPosition.x)
                {
                    if (UpDownSearch(piecePos.x, piecePos.y, kingPosition.y))
                        return true;
                }
                else if (piecePos.y == kingPosition.y)
                {
                    if (LeftRightSearch(piecePos.x, piecePos.y, kingPosition.x))
                        return true;
                }
                else if (Mathf.Abs(piecePos.x - kingPosition.x) == Mathf.Abs(piecePos.y - kingPosition.y))
                {
                    if (DiagonalSearch(piecePos, kingPosition))
                        return true;
                }
                break;
            case ChessPieceType.King:
                if (Mathf.Abs(piecePos.x - kingPosition.x) <= 1 && Mathf.Abs(piecePos.y - kingPosition.y) <= 1)
                {
                    return true;
                }
                break;
            case ChessPieceType.Pawn:
                if (piece.color == "white")
                {
                    if ((piecePos.x == kingPosition.x - 1 || piecePos.x == kingPosition.x + 1) && piecePos.y == kingPosition.y - 1)
                    {
                        return true;
                    }
                }
                else
                {
                    if ((piecePos.x == kingPosition.x - 1 || piecePos.x == kingPosition.x + 1) && piecePos.y == kingPosition.y + 1)
                    {
                        return true;
                    }
                }
                break;
            default:
                Debug.Log("Unknown piece type: " + piece.type);
                break;
        }
        return false;
    }
    bool LeftRightSearch(float piece_x, float piece_y, float king_x)
    {
        for (float i = Mathf.Min(piece_x, king_x) + 1; i < Mathf.Max(piece_x, king_x); i++)
        {
            if (puzzleSetup._tiles.TryGetValue(new Vector2(i, piece_y), out PuzzleTile targetTile))
            {
                if (targetTile.currentPiece != null)
                {
                    return false;
                }
            }
        }
        return true;
    }
    bool UpDownSearch(float piece_x, float piece_y, float king_y)
    {
        for (float i = Mathf.Min(piece_y, king_y) + 1; i < Mathf.Max(piece_y, king_y); i++)
        {
            if (puzzleSetup._tiles.TryGetValue(new Vector2(piece_x, i), out PuzzleTile targetTile))
            {
                if (targetTile.currentPiece != null)
                {
                    return false;
                }
            }
        }
        return true;
    }
    bool DiagonalSearch(Vector2 piecePos, Vector2 kingPosition)
    {
        int xDirection = (kingPosition.x > piecePos.x) ? 1 : -1;
        int yDirection = (kingPosition.y > piecePos.y) ? 1 : -1;

        int steps = Mathf.Abs((int)(kingPosition.x - piecePos.x));

        for (int i = 1; i < steps; i++)
        {
            Vector2 newPos = new Vector2(piecePos.x + i * xDirection, piecePos.y + i * yDirection);
            if (puzzleSetup._tiles.TryGetValue(newPos, out PuzzleTile targetTile))
            {
                if (targetTile.currentPiece != null)
                {
                    return false;
                }
            }
        }
        return true;
    }
    public void SetHighlight(bool enabled)
    {
        _highlight.enabled = enabled;
    }
    public void SetPiece(ChessPiece piece)
    {
        currentPiece = piece;
    }
    public void ClearPiece()
    {
        currentPiece = null;
    }
    public bool IsHighlighted()
    {
        return _highlight.enabled;
    }
    private GameObject FindInactiveObjectByName(string name)
    {
        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        foreach (Transform t in allTransforms)
        {
            if (t.hideFlags == HideFlags.None && t.name == name)
            {
                return t.gameObject;
            }
        }
        return null;
    }
}