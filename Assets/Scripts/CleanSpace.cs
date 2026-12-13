using UnityEngine;

public class CleanSpace : MonoBehaviour
{
    public GameManager gameManager;


    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }
    void OnTriggerEnter2D(Collider2D collider)
    {
        StartCoroutine(gameManager.WaitForASecond(collider));
    }

}
