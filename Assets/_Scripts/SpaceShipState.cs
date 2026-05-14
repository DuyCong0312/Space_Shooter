using UnityEngine;

public class SpaceShipState : MonoBehaviour
{
    public enum State{Idle, Recovery};

    private State currentState;

    [SerializeField] private float recoveryTime = 3f;
    [SerializeField] private float flashInterval = 0.15f;

    private float recoveryTimer; 
    private float flashTimer;

    private FlashSprite flashSprite;
    private SpriteRenderer sr;
    private Collider2D coll;
    private bool flashOn;

    public void SetState(State state)
    {
        currentState = state; 

        if (state == State.Recovery)
        {
            recoveryTimer = recoveryTime; 
            flashTimer = 0f;
            flashOn = false;
            coll.enabled = false;
        }
        else if (state == State.Idle)
        {
            coll.enabled = true;
            sr.color = Color.white;
        }
    }

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        coll = GetComponent<Collider2D>();
        flashSprite = GetComponent<FlashSprite>();
        SetState(State.Idle);
    }

    private void Update()
    {
        ActionInState();
    }

    private void ActionInState()
    {
        switch(currentState)
        {
            case State.Idle:
                break;
            case State.Recovery:
                Recovery();
                break;
        }
    }

    private void Recovery()
    {
        recoveryTimer -= Time.deltaTime;
        flashTimer -= Time.deltaTime;

        if (flashTimer <= 0f)
        {
            flashTimer = flashInterval;

            flashOn = !flashOn;
            if (flashOn)
            {
                flashSprite.Flash();
            }
        }

        if (recoveryTimer <= 0f)
        {
            SetState(State.Idle);
        }
    }
}
