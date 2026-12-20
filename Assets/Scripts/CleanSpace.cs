using UnityEngine;

public class CleanSpace : MonoBehaviour
{
    public GameManager gameManager;
    public BoxCollider2D mainCollider;


    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        mainCollider = gameObject.GetComponent<BoxCollider2D>();
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        mainCollider.enabled = false;
        StartCoroutine(gameManager.WaitForASecond(collider, mainCollider));
    }

}
