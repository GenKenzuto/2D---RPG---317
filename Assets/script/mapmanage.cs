using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;
public class mapmanage : MonoBehaviour
    
{
    [SerializeField] private inputPlayer player;
    public inputPlayer Player { get { return player; } }

    [SerializeField] private Tilemap map;
    public Tilemap Map { get { return map; } }

    [SerializeField] private GameObject playerPrefab;

    public static mapmanage Instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
        switch (Setting.newGame)
        {
            case true:
                generatePlayer();
                break;
            case false:
                player = GetPlayer();
                break;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void generatePlayer() 
    {
        GameObject playerObj = Instantiate(playerPrefab);
        player = playerObj.GetComponent<inputPlayer>();
        Setting.newGame = false;
    }
    public inputPlayer GetPlayer()
    {
        return FindAnyObjectByType<inputPlayer>();
    }
}
