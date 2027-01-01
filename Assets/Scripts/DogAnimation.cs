using UnityEngine;

public class DogAnimation : MonoBehaviour
{
    public Sprite stand;
    public Sprite wag;
    public Sprite blink;
    public Sprite[] walk;

    public float startX = 12f;
    public float stopX = 0f;
    public float walkSpeed = 2f;
    public float stepSpeed = 8f;   // walking pictures per second

    SpriteRenderer picture;
    Dog dog;
    float timer;
    bool arrived;

    void Start()
    {
        picture = GetComponent<SpriteRenderer>();
        dog = GetComponent<Dog>();

        // Start off the screen, and pause his stats until he arrives
        transform.position = new Vector3(startX, transform.position.y, 0f);
        dog.enabled = false;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!arrived) WalkIn();
        else if (dog.isAlive) Idle();
        else picture.sprite = blink;
    }

    void WalkIn()
    {
        int frame = (int)(timer * stepSpeed) % walk.Length;
        picture.sprite = walk[frame];

        Vector3 target = new Vector3(stopX, transform.position.y, 0f);
        transform.position = Vector3.MoveTowards(transform.position, target, walkSpeed * Time.deltaTime);

        if (transform.position.x == stopX)
        {
            arrived = true;
            dog.enabled = true;
            timer = 0f;
        }
    }

    void Idle()
    {
        // Every 3 seconds: wag most of the time, then blink
        float t = timer % 3f;

        if (t > 2.8f) picture.sprite = blink;
        else if ((int)(t / 0.35f) % 2 == 0) picture.sprite = stand;
        else picture.sprite = wag;
    }
}