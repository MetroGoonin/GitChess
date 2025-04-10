using UnityEngine;

public class Button : MonoBehaviour
{
    public PuzzleSetup puzzleSetup;
    public void NewPuzzle()
    {
        puzzleSetup.outer = 0;
        puzzleSetup.index++;
        puzzleSetup.ClearMoves();
        puzzleSetup.fenotype.getFEN(puzzleSetup.index);
        puzzleSetup.SetupChessPieces();
        puzzleSetup.gameOver = false;
    }
    public void ResetPuzzle()
    {
        puzzleSetup.outer=0;
        puzzleSetup.clearhighlight();
        puzzleSetup.ClearMoves();
        puzzleSetup.SetupChessPieces();
        puzzleSetup.gameOver = false;
    }
}
