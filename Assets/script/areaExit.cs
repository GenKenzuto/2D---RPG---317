using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class areaExit : MonoBehaviour

{
    [SerializeField] private string sceneToLoad;
    [SerializeField] private GameObject spawnPosition;
    public GameObject SpawnPosition { get { return spawnPosition; } }
    [SerializeField] private int enterPointId;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
           SceneManager.LoadScene(sceneToLoad);
            Setting.interpointid = enterPointId;
            Setting.iswarp = true;

        }
    }
}
