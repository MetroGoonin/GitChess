using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
public class PuzzleSetup : MonoBehaviour
{
    public int index = 0;
    [HideInInspector]
    public char[] FEN;
    public char[,] moves = new char[100, 100];
    public bool gameOver = false;
    public int turn = 0;
    public FENOTYPE fenotype;
    public TextMeshProUGUI turnTextInstance;
    public PuzzleTile tilePrefab;
    public bool isPieceSelected = false;
    public ChessPiece chessPiecePrefab;
    public Sprite[] chessPieceSprites;
    public int _width, _height;
    public Transform _cam;
    public Dictionary<Vector2, PuzzleTile> _tiles = new Dictionary<Vector2, PuzzleTile>();
    public bool canMove = false;
    //metro
    public TextMeshProUGUI labelPrefab;
    public Transform labelParent;
    public AudioSource src;
    public AudioClip black_pawn, white_pawn, black_queen, white_queen, black_piece, white_piece, black_capture, white_capture, check, checkmate, select;
    private List<TextMeshProUGUI> letterLabels = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> numberLabels = new List<TextMeshProUGUI>();
    private ChessPiece passantPawn = null;
    [SerializeField] private TMPro.TextMeshProUGUI whitemove;
    [SerializeField] private TMPro.TextMeshProUGUI blackmove;
    [SerializeField] private TMPro.TextMeshProUGUI upnext;
    [SerializeField] private Transform Parentposition1;
    [SerializeField] private Transform Parentposition2;
    public int outer = 0;
    // [SerializeField] private Transform Parentposition3;
    private int moveCount = 1, pivot1 = 20;

    public int turnone = 0;
    public char turnColor = 'w';
    public string playerColor = "white";
    void Start()
    {
        GenerateBoard();
        fenotype = GetComponent<FENOTYPE>();
        fenotype.LoadFENFile();
        fenotype.getFEN(0);
        SetupChessPieces();
    }
    void sound()
    {
        src.Play();
    }

    void GenerateBoard()
    {
        int screenWidth = Screen.width;
        int screenHeight = Screen.height;
        float widthScale = screenWidth / 1068f;
        float heightScale = screenHeight / 601f;
        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                var spawnedTile = Instantiate(tilePrefab, new Vector3(x, y), Quaternion.identity);
                spawnedTile.name = $"{(char)('a' + x)}{y + 1}";

                var isOffset = (x % 2 == 0 && y % 2 == 1) || (x % 2 == 1 && y % 2 == 0);
                spawnedTile.Init(isOffset);
                spawnedTile.puzzleSetup = this;

                _tiles[new Vector2(x, y)] = spawnedTile;
            }
        }
        _cam.transform.position = new Vector3((float)_width / 2 - 0.5f, (float)_height / 2 - 0.5f, -10);
        Color otherColor = new Color32(0x1A, 0x69, 0x63, 0xFF); // Color #1A6963
        for (int x = 0; x < _width; x++)
        {
            Vector3 worldPosition = new Vector3(x, -1, 0);
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
            var letterLabel = Instantiate(labelPrefab, labelParent);
            letterLabel.text = ((char)('a' + x)).ToString();
            if (x % 2 == 1)
            {
                letterLabel.color = otherColor;
            }
            screenPosition.x += 137 * widthScale;
            screenPosition.y += 18 * heightScale;
            letterLabel.transform.position = screenPosition;
            letterLabels.Add(letterLabel);
        }
        for (int y = 0; y < _height; y++)
        {
            Vector3 worldPosition = new Vector3(-1, y, 0);
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(worldPosition);
            var numberLabel = Instantiate(labelPrefab, labelParent);
            numberLabel.text = (y + 1).ToString();
            if (y % 2 == 1)
            {
                numberLabel.color = otherColor;
            }
            screenPosition.x += 146 * widthScale;
            screenPosition.y += 5 * heightScale;
            numberLabel.transform.position = screenPosition;
            numberLabels.Add(numberLabel);
        }
    }
    public void SetupChessPieces()
    {
        foreach (var tile in _tiles.Values)
        {
            tile._highlight.enabled = false;
            tile._checkmate.enabled = false;
            tile._inCheck.enabled = false;
            if (tile.currentPiece != null)
            {
                Destroy(tile.currentPiece.gameObject);
                tile.currentPiece = null;
            }
        }
        int ind = 0;//current of FEN
        int row = _height - 1; // Start from the top row (FEN starts from the top)
        int col = 0; // Start from the first column
        while (ind < FEN.Length && FEN[ind] != ' ')//pieces
        {
            if ((row == 0 && col > 7))
            {
                break;
            }
            else if (FEN[ind] == '/') // Move to the next row
            {
                row--;
                col = 0; // Reset column index
            }
            else if (char.IsDigit(FEN[ind])) // Empty squares
            {
                col += FEN[ind] - '0'; // Skip the number of empty squares
            }
            else // Chess pieces
            {
                Vector2 position = new Vector2(col, row);

                switch (FEN[ind])
                {
                    case 'r':
                        SpawnChessPiece(ChessPieceType.Rook, position, chessPieceSprites[5], "black");
                        break;
                    case 'n':
                        SpawnChessPiece(ChessPieceType.Knight, position, chessPieceSprites[2], "black");
                        break;
                    case 'b':
                        SpawnChessPiece(ChessPieceType.Bishop, position, chessPieceSprites[0], "black");
                        break;
                    case 'q':
                        SpawnChessPiece(ChessPieceType.Queen, position, chessPieceSprites[4], "black");
                        break;
                    case 'k':
                        SpawnChessPiece(ChessPieceType.King, position, chessPieceSprites[1], "black");
                        break;
                    case 'p':
                        SpawnChessPiece(ChessPieceType.Pawn, position, chessPieceSprites[3], "black");
                        break;
                    case 'R':
                        SpawnChessPiece(ChessPieceType.Rook, position, chessPieceSprites[11], "white");
                        break;
                    case 'N':
                        SpawnChessPiece(ChessPieceType.Knight, position, chessPieceSprites[8], "white");
                        break;
                    case 'B':
                        SpawnChessPiece(ChessPieceType.Bishop, position, chessPieceSprites[6], "white");
                        break;
                    case 'Q':
                        SpawnChessPiece(ChessPieceType.Queen, position, chessPieceSprites[10], "white");
                        break;
                    case 'K':
                        SpawnChessPiece(ChessPieceType.King, position, chessPieceSprites[7], "white");
                        break;
                    case 'P':
                        SpawnChessPiece(ChessPieceType.Pawn, position, chessPieceSprites[9], "white");
                        break;
                }
                col++; // Move to the next column
            }
            ind++;
        }
        ind++;
        turnColor = FEN[ind];
        if (turnColor == 'w')
        {
            playerColor = "white";
        }
        else
        {
            playerColor = "black";
        }
        ind += 2;
        if (FEN[ind] != '-')
            while (ind < FEN.Length && FEN[ind] != ' ')//castle rights
            {
                switch (FEN[ind])
                {
                    case 'k':
                        _tiles[new Vector2(7, 7)].currentPiece.hasMoved = false;
                        _tiles[new Vector2(4, 7)].currentPiece.hasMoved = false;
                        break;
                    case 'q':
                        _tiles[new Vector2(0, 7)].currentPiece.hasMoved = false;
                        _tiles[new Vector2(4, 7)].currentPiece.hasMoved = false;
                        break;
                    case 'K':
                        _tiles[new Vector2(7, 0)].currentPiece.hasMoved = false;
                        _tiles[new Vector2(4, 0)].currentPiece.hasMoved = false;
                        break;
                    case 'Q':
                        _tiles[new Vector2(0, 0)].currentPiece.hasMoved = false;
                        _tiles[new Vector2(4, 0)].currentPiece.hasMoved = false;
                        break;
                }
                ind++;
            }
        if (FEN[ind] == '-')
            ind += 2;
        else
            ind++;
        if (FEN[ind] != '-')
        {
            int x = FEN[ind] - 'a';
            int y = FEN[ind + 1] - '1';
            if (y == 2 && _tiles[new Vector2(x, y + 1)].currentPiece != null && _tiles[new Vector2(x, y + 1)].currentPiece.color == "white")
            {
                _tiles[new Vector2(x, y + 1)].currentPiece.isPassantable = true;
                passantPawn = _tiles[new Vector2(x, y + 1)].currentPiece;
            }
            else if (y == 5 && _tiles[new Vector2(x, y - 1)].currentPiece != null && _tiles[new Vector2(x, y - 1)].currentPiece.color == "black")
            {
                _tiles[new Vector2(x, y - 1)].currentPiece.isPassantable = true;
                passantPawn = _tiles[new Vector2(x, y - 1)].currentPiece;
            }

        }
        // not counting halfmoves for now might add later
        if (FEN[ind] == '-')
            ind += 4;
        else
            ind += 5;
        turn = 0;
        if (ind < FEN.Length && FEN[ind] != '-' && FEN[ind] != ' ')
        {
            while (ind < FEN.Length && FEN[ind] != ' ')
            {
                turn = turn * 10 + FEN[ind] - '0';
                ind++;
            }
            turn--;
            turn *= 2;
        }
        if (turnColor != 'w')
            turn++;
        if (turn < 0)
            turn = 0;
        turnone = turn;
        if (passantPawn != null)
        {
            passantPawn.becamePassantable = turn;
        }
        ind++;
        int i = 0;
        while (ind < FEN.Length && FEN[ind] != '|')
        {
            int j = 0;
            while (ind < FEN.Length && FEN[ind] != ' ' && FEN[ind] != '|')
            {
                moves[i, j] = FEN[ind];
                ind++;
                j++;
            }
            i++;
            ind++;
        }
        if (turn % 2 == 1)
        {
            var Label = Instantiate(whitemove, Parentposition1);
            Label.text = moveCount + ".-";
            moveCount++;
            RectTransform rectTransform = Label.GetComponent<RectTransform>();
            rectTransform.anchoredPosition += new Vector2(0, -pivot1);
            upnext.text = "Black to move";
        }
        else
            upnext.text = "White to move";

    }
    public void SpawnChessPiece(ChessPieceType type, Vector2 position, Sprite sprite, string color)
    {
        var spawnedPiece = Instantiate(chessPiecePrefab, new Vector3(position.x, position.y), Quaternion.identity);
        spawnedPiece.transform.localScale = new Vector3(0.65f, 0.65f, 1f);
        spawnedPiece.Init(type, sprite, color);
        spawnedPiece.name = $"{type}";
        if (spawnedPiece.type == ChessPieceType.King || spawnedPiece.type == ChessPieceType.Rook)
        {
            spawnedPiece.hasMoved = true;
        }
        if (_tiles.TryGetValue(position, out PuzzleTile tile))
        {
            tile.SetPiece(spawnedPiece);
        }
    }
    public void pawnChessPieceNew(Vector2 position, int x, bool iswhite)
    {
        if (iswhite)
            SpawnChessPiece(ChessPieceType.Queen, position, chessPieceSprites[x], "white");
        else
            SpawnChessPiece(ChessPieceType.Queen, position, chessPieceSprites[x], "black");
    }
    public void newMove(char[] move)
    {
        string currentMove = new string(move);
        // bool same = false;
        int i = 0;
        if (outer < moves.GetLength(0))
        {
            bool isSameMove = true;
            while (i < moves.GetLength(1) && i < move.Length)
            {
                // Check if either value is null
                if (moves[outer, i] == null || move[i] == null)
                {
                    if (moves[outer, i] != move[i]) // If one is null and the other is not, they are not the same
                    {
                        isSameMove = false;
                        break;
                    }
                }
                else if (moves[outer, i] != move[i]) // Compare the actual values
                {
                    isSameMove = false;
                    break;
                }
                i++;
            }
            // Check if both arrays ended at the same length
            if (isSameMove )
            {
                Debug.Log("same move");
            }
            else
            {
                Debug.Log("not same move");
            }
        }
        outer++;


        if (turn % 2 == 1)
        {
            var Label = Instantiate(whitemove, Parentposition1);
            Label.text = moveCount + "." + currentMove;
            moveCount++;
            RectTransform rectTransform = Label.GetComponent<RectTransform>();
            rectTransform.anchoredPosition += new Vector2(0, -pivot1);
        }
        else
        {
            var Label = Instantiate(blackmove, Parentposition2);
            Label.text = currentMove;
            RectTransform rectTransform = Label.GetComponent<RectTransform>();
            rectTransform.anchoredPosition += new Vector2(0, -pivot1);
            pivot1 += 30;
        }
    }
    public void ClearMoves()
    {
        foreach (Transform child in Parentposition1)
        {
            Destroy(child.gameObject);
        }
        foreach (Transform child in Parentposition2)
        {
            Destroy(child.gameObject);
        }
        moveCount = 1;
        pivot1 = 20;
    }
    public void clearhighlight()
    {
        foreach (var tile in _tiles.Values)
        {
            tile._possibleAttack.enabled = false;
            tile._possibleMove.enabled = false;
            tile.SetHighlight(false);
            tile._possibleCastle.enabled = false;
        }
    }
}

