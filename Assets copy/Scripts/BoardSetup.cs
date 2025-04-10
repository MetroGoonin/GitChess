using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
public class BoardSetup : MonoBehaviour
{
    public string _FEN;
    char[] FEN;
    public bool gameOver = false;
    public int turn = 0;

    public TextMeshProUGUI turnTextInstance;
    public Tile tilePrefab;
    public bool isPieceSelected = false;
    public ChessPiece chessPiecePrefab;
    public Sprite[] chessPieceSprites;
    public int _width, _height;
    public Transform _cam;
    public Dictionary<Vector2, Tile> _tiles = new Dictionary<Vector2, Tile>();
    public bool canMove = false;
    public TextMeshProUGUI labelPrefab;
    public Transform labelParent;
    public AudioSource src;
    public AudioClip black_pawn, white_pawn, black_queen, white_queen, black_piece, white_piece, black_capture, white_capture, check, checkmate, select;
    private List<TextMeshProUGUI> letterLabels = new List<TextMeshProUGUI>();
    private List<TextMeshProUGUI> numberLabels = new List<TextMeshProUGUI>();
    private ChessPiece passantPawn = null;
    public int turnone = 0;

    void Start()
    {
        GenerateBoard();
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
                spawnedTile.name = $"Tile {(char)('a' + x)} {y + 1}";

                var isOffset = (x % 2 == 0 && y % 2 == 1) || (x % 2 == 1 && y % 2 == 0);
                spawnedTile.Init(isOffset);
                spawnedTile.boardSetup = this;

                _tiles[new Vector2(x, y)] = spawnedTile;
            }
        }
        _cam.transform.position = new Vector3((float)_width / 2 - 0.5f, (float)_height / 2 - 0.5f, -10);
        Color otherColor = new Color32(0xE8, 0xDF, 0xD0, 0xFF); // Colorrgb(0, 0, 0)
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
    void SetupChessPieces()
    {
        foreach (char c in _FEN)
        {
            FEN = _FEN.ToCharArray();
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
        char turnColor = FEN[ind];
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
        if (ind<FEN.Length && FEN[ind] != '-' && FEN[ind] != ' ')
        {
            while (ind < FEN.Length)
            {
                turn = turn * 10 + FEN[ind] - '0';
                ind++;
            }
            turn--;
            turn *= 2;
        }
        if (turnColor != 'w')
            turn++;
        turnone = turn;
        if (passantPawn != null)
        {
            passantPawn.becamePassantable = turn;
        }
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
        if (_tiles.TryGetValue(position, out Tile tile))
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
}

