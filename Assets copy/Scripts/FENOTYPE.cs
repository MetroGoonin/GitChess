using UnityEngine;
using System.IO;
public class FENOTYPE : MonoBehaviour
{
    private PuzzleSetup puzzleSetup;
    private string[] lines;

public void LoadFENFile()
{
    TextAsset file = Resources.Load<TextAsset>("FEN");
    if (file != null)
    {
        lines = file.text.Split('\n');
    }
    else
    {
        Debug.LogError("File not found in Resources folder!");
    }
}

public void getFEN(int index)
{
    if (lines == null || lines.Length == 0)
    {
        Debug.LogError("FEN file not loaded! Call LoadFENFile() first.");
        return;
    }

    puzzleSetup = GetComponent<PuzzleSetup>();
    puzzleSetup.FEN = lines[index].ToCharArray();
}
}
