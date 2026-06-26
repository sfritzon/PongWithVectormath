using System.Runtime.InteropServices;
using UnityEngine;

public class BallController : MonoBehaviour
{
    private const string DllName = "VectorMathematics";

    [StructLayout(LayoutKind.Sequential)]
    private struct Vec2
    {
        public float x, y;
    }
    
    [DllImport(DllName)] private static extern Vec2 Vector2Add(Vec2 a, Vec2 b);
    [DllImport(DllName)] private static extern Vec2 Vector2Scale(Vec2 v, float k);
    [DllImport(DllName)] private static extern Vec2 Vector2Reflect(Vec2 v, Vec2 normal);
    [DllImport(DllName)] private static extern Vec2 Vector2Lerp(Vec2 a, Vec2 b, float t);
    [DllImport(DllName)] private static extern Vec2 Vector2Normalize(Vec2 v);


    [Header("Ball Settings")] 
    public float ballSpeed = 6.0f;
    public float bounciness = 1.2f;

    [Header("Boundaries")] 
    public float topBoundary = 5f;
    public float bottomBoundary = -5f;
    public float leftBoundary = -8.5f;
    public float rightBoundary = 8.5f;

    [Header("Paddle References")] 
    public GameObject leftPaddle;
    public GameObject rightPaddle;
    
    [Header("Paddle Size")]
    public float paddleWidth = 0.3f;
    public float paddleHeight = 1.5f;

    private Vec2 _direction;
    private bool isMoving = false;
    private bool isWaiting = true;
    private float baseBallSpeed;


    void Start()
    {
        baseBallSpeed = ballSpeed;
        transform.position = new Vector3(0f, 0f, transform.position.z);

        // Listen for score changes and reset ball
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged += OnScoreChanged;
    }
    
    
    void OnDestroy()
    {
        // Unsubscribe to avoid memory leaks!
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= OnScoreChanged;
    }

    private void OnScoreChanged(int left, int right)
    {
        ResetBall();
    }

    
    void Update()
    {
        if (isWaiting)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                LaunchBall();
            }

            return;
        }

        if (!isMoving)
        {
            return;
        }
        
        MoveBall();
        CheckTopBottomBoundary();
        CheckPaddleCollision();
        CheckLeftRightBoundary();
    }
    
    
    private void LaunchBall()
    { 
        ballSpeed = baseBallSpeed;
        
        transform.position = new Vector3(0f, 0f, transform.position.z);

        float angle = 0f;
        int quadtrant = Random.Range(0, 4);

        switch (quadtrant)
        {
            case 0:
                angle = Random.Range(15f, 65f);
                break;
            case 1:
                angle = Random.Range(115f, 165f);
                break;
            case 2:
                angle = Random.Range(195f, 245f);
                break;
            case 3:
                angle = Random.Range(295f, 345f);
                break;
        }
        
        float radians = angle  * Mathf.Deg2Rad;

        _direction = new Vec2
        {
            x = Mathf.Cos(radians),
            y = Mathf.Sin(radians)
        };

        _direction = Vector2Normalize(_direction);
        
        isMoving = true;
        isWaiting = false;
    }


    private void MoveBall()
    {
        Vec2 deltaMove = Vector2Scale(_direction, ballSpeed * Time.deltaTime);
        
        Vec2 currentPos = new Vec2
        {
            x = transform.position.x,
            y = transform.position.y
        };
        
        Vec2 newPos = Vector2Add(currentPos, deltaMove);
        
        transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
    }
    
    
    private void CheckTopBottomBoundary()
    {
        if (transform.position.y >= topBoundary)
        {
            AudioManager.Instance?.PlayBallBounce();
            
            Vec2 wallNormal = new Vec2 { x = 0f, y = -1f };
            _direction = Vector2Reflect(_direction, wallNormal);
            _direction = Vector2Normalize(_direction);

            transform.position = new Vector3(
                transform.position.x,
                topBoundary - 0.01f,
                transform.position.z
            );
        }
        else if (transform.position.y <= bottomBoundary)
        {
            AudioManager.Instance?.PlayBallBounce();
            
            Vec2 wallNormal = new Vec2 { x = 0f, y = 1f };
            _direction = Vector2Reflect(_direction, wallNormal);
            _direction = Vector2Normalize(_direction);

            transform.position = new Vector3(
                transform.position.x,
                bottomBoundary + 0.01f,
                transform.position.z
            );
        }
    }
    
    
    public void ResetBall()
    {
        isMoving   = false;
        isWaiting  = true;
        ballSpeed  = baseBallSpeed;
        transform.position = new Vector3(0f, 0f, transform.position.z);
    }


    private void CheckPaddleCollision()
    {
        CheckSinglePaddle(leftPaddle, isLeftPaddle: true);
        CheckSinglePaddle(rightPaddle, isLeftPaddle: false);
    }


    private void CheckSinglePaddle(GameObject paddle, bool isLeftPaddle)
    {
        if (paddle == null) return;

        float paddleX = paddle.transform.position.x;
        float paddleY = paddle.transform.position.y;
        float ballX   = transform.position.x;
        float ballY   = transform.position.y;

        bool withinX = isLeftPaddle
            ? ballX <= paddleX + paddleWidth && ballX >= paddleX - paddleWidth
            : ballX >= paddleX - paddleWidth && ballX <= paddleX + paddleWidth;

        bool withinY = ballY <= paddleY + paddleHeight / 2f
                       && ballY >= paddleY - paddleHeight / 2f;

        if (withinX && withinY)
        {
            if (isLeftPaddle)
                AudioManager.Instance?.PlayLeftPaddleHit();
            else
                AudioManager.Instance?.PlayRightPaddleHit();
            
            // Vector2Reflect
            Vec2 paddleNormal = isLeftPaddle
                ? new Vec2 { x =  1f, y = 0f }
                : new Vec2 { x = -1f, y = 0f };

            _direction = Vector2Reflect(_direction, paddleNormal);
            _direction = Vector2Normalize(_direction);

            // Vector2Lerp
            float targetSpeed = ballSpeed * bounciness;
            Vec2 currentSpeedVec = new Vec2 { x = ballSpeed,     y = 0f };
            Vec2 targetSpeedVec  = new Vec2 { x = targetSpeed,   y = 0f };
            Vec2 lerpedSpeed     = Vector2Lerp(currentSpeedVec, targetSpeedVec, 0.5f);
            ballSpeed = lerpedSpeed.x;

            float pushOut = isLeftPaddle
                ? paddleX + paddleWidth + 0.05f
                : paddleX - paddleWidth - 0.05f;

            transform.position = new Vector3(
                pushOut,
                transform.position.y,
                transform.position.z
            );
        }
    }


    private void CheckLeftRightBoundary()
    {
        if (transform.position.x <= leftBoundary)
        {
            AudioManager.Instance?.PlayBallOutOfBounds();
            ScoreManager.Instance?.AddPoint(leftPlayerScored: false);
            ResetBall();
        }
        else if (transform.position.x >= rightBoundary)
        {
            AudioManager.Instance?.PlayBallOutOfBounds();
            ScoreManager.Instance?.AddPoint(leftPlayerScored: true);
            ResetBall();
        }
    }
}