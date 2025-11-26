using UnityEngine;

public class Ball : MonoBehaviour
{
    private int [] possibleDirections;
    private int randomX;
    private int randomY;

    public int ballVel = 5;

    private int ballVelCurrent;
    public int aumentoVel = 2;

    public Rigidbody2D rigidBody;

    public GameManager gameManager;

    void Awake()
    {
        ballVelCurrent = ballVel;

        possibleDirections = new int[] {ballVel, ballVel* (-1) };

        SpawnBall();
    }

    
    //La palla perde velocità se colpisce bordi del paddle, Gli voglio incrementare la velocità ogni volta che colpisce un paddle, così il gioco diventa sempre più veloce. 
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            ballVelCurrent += aumentoVel;
            Vector2 dir = rigidBody.linearVelocity.normalized;
            rigidBody.linearVelocity = dir * ballVelCurrent;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("ExitL"))
        {
            //GameManager gm = FindAnyObjectByType<GameManager>(); Non faccio così perchè riporto la pallina dall'oltre tompa e la riuso, non la distruggo per creare una nuova, anche se potrei fare prefab della pallina e crearne una nuova ogni volta, magari con palline che hanno abilità speciali...wow ho avuto una bella idea HAHAHAH
            gameManager.ExitSx();
            Debug.Log("uscito SX");

        }else if (collision.gameObject.CompareTag("ExitR"))
        {
            gameManager.ExitDx();
            Debug.Log("uscito DX");
        }

        Invoke("SpawnBall", 1f);
    }

    private void SpawnBall()
    {

        gameObject.transform.position = new Vector2 (0,0);
        randomX = possibleDirections[Random.Range(0,2)];
        randomY = possibleDirections[Random.Range(0,2)];

        ballVelCurrent = ballVel;

        rigidBody.linearVelocity = new Vector2(randomX,randomY);

    }

}


