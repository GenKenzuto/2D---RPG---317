using UnityEngine;
using UnityEngine.Tilemaps;

public class CamaraDetected : MonoBehaviour
{
    [SerializeField] private Camera cam;

    [SerializeField] private Transform target;

    

    public static CamaraDetected instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // cam = Camera.main;
        instance = this;
        target = mapmanage.Instance.Player.transform;
    }

    // Update is called once per frame
    void Update()
    {
        cam = Camera.main;
    }

    private void LateUpdate()
    {
       cam.transform.position = new Vector3(target.position.x, target.position.y, cam.transform.position.z);
    }
}

