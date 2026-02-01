using UnityEngine;
using Board.Input;
using UnityEngine.InputSystem.UI;

public class CheckersGame : MonoBehaviour
{
    public GameObject tilePrefab;
    public GameObject piecePrefab;

    public Color colorWhiteBoard = Color.white;
    public Color colorBlackBoard = Color.black;
    public Color colorPlayer1 = Color.red;
    public Color colorPlayer2 = Color.blue;

    private GameObject[,] pieces = new GameObject[8, 8];
    private PieceData selectedPiece = null;
    private bool isPlayer1Turn = true;

    private class PieceData
    {
        public int x, y;
        public bool isPlayer1;
        public GameObject obj;
    }

//     void Awake()
//     {
// #if UNITY_ANDROID && !UNITY_EDITOR
//     GetComponent<BoardUIInputModule>().enabled = true;
//     GetComponent<InputSystemUIInputModule>().enabled = false;
// #else
//         GetComponent<BoardUIInputModule>().enabled = false;
//         GetComponent<InputSystemUIInputModule>().enabled = true;
// #endif
//     }


    void Start()
    {
        GenerateBoard();
    }

    void Update()
    {
        var contacts = BoardInput.GetActiveContacts(BoardContactType.Finger);

        foreach (var contact in contacts)
        {
            Debug.Log($"{contact}!");
            if (contact.phase == BoardContactPhase.Began)
            {
                HandleTouch(contact.screenPosition);
                
            }
        }
    }

    void HandleTouch(Vector2 screenPosition)
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, 10f));
        Vector2 worldPos2D = new Vector2(worldPos.x, worldPos.y);
        
        int x = Mathf.RoundToInt(worldPos2D.x);
        int y = Mathf.RoundToInt(worldPos2D.y);

        if (x < 0 || x > 7 || y < 0 || y > 7) return;

        if (pieces[x, y] != null)
        {
            bool isP1Piece = pieces[x, y].GetComponent<SpriteRenderer>().color == colorPlayer1;

            if (isP1Piece == isPlayer1Turn)
            {
                selectedPiece = new PieceData { x=x, y=y, isPlayer1=isPlayer1Turn, obj= pieces[x,y] };
                Debug.Log($"Selected {x},{y}");
            }
        }
        else if (selectedPiece != null)
        {
            TryMove(selectedPiece.x, selectedPiece.y, x, y);
        }
    }

    void TryMove(int startX, int startY, int endX, int endY)
    {
        int forward = selectedPiece.isPlayer1 ? 1 : -1;
        int dx = endX - startX;
        int dy = endY - startY;

        if (Mathf.Abs(dx) == 1 && dy == forward)
        {
            ExecuteMove(endX, endY);
            return;
        }

        if (Mathf.Abs(dx) == 2 && dy == forward * 2)
        {
            int midX = startX + dx / 2;
            int midY = startY + dy / 2;
            GameObject midPiece = pieces[midX, midY];

            if (midPiece != null)
            {
                Color midColor = midPiece.GetComponent<SpriteRenderer>().color;
                Color myColor = selectedPiece.isPlayer1 ? colorPlayer1 : colorPlayer2;

                if (midColor != myColor)
                {
                    Destroy(midPiece);
                    pieces[midX, midY] = null;
                    ExecuteMove(endX, endY);
                }
            }
        }
    }

    void ExecuteMove(int targetX, int targetY)
    {
        selectedPiece.obj.transform.position = new Vector2(targetX, targetY);
        pieces[targetX, targetY] = selectedPiece.obj;
        pieces[selectedPiece.x, selectedPiece.y] = null;

        selectedPiece = null;
        isPlayer1Turn = !isPlayer1Turn;
    }
    
    void GenerateBoard()
    {
        foreach (Transform child in transform) Destroy(child.gameObject);

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                GameObject tile = Instantiate(tilePrefab, new Vector2(x, y), Quaternion.identity);
                tile.transform.SetParent(transform);
                tile.name = $"Tile_{x}_{y}";

                bool isDark = (x + y) % 2 != 0;
                SpriteRenderer sr = tile.GetComponent<SpriteRenderer>();
                sr.color = isDark ? colorBlackBoard : colorWhiteBoard;

                sr.sortingOrder = 0;

                if (isDark)
                {
                    if (y < 3) SpawnPiece(x, y, true);
                    else if (y > 4) SpawnPiece(x, y, false);
                }
            }
        }
    }

    void SpawnPiece(int x, int y, bool isPlayer1)
    {
        GameObject p = Instantiate(piecePrefab, new Vector2(x, y), Quaternion.identity);
        p.transform.SetParent(transform);

        SpriteRenderer sr = p.GetComponent<SpriteRenderer>();
        sr.color = isPlayer1 ? colorPlayer1 : colorPlayer2;
        sr.sortingOrder = 1;

        pieces[x, y] = p;
    }
}
