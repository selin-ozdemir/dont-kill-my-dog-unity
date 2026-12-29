using UnityEngine;

public class Dog : MonoBehaviour
{
    public string dogName = "Max";
    public string breed = "Husky";

    public float energy = 80f;
    public float fullness = 70f;
    public float hygiene = 80f;
    public bool isAlive = true;

    // How much each stat drops per second
    public float energyLoss = 1f;
    public float fullnessLoss = 1f;
    public float hygieneLoss = 0.5f;

    void Update()
    {
        if (!isAlive) return;

        energy -= energyLoss * Time.deltaTime;
        fullness -= fullnessLoss * Time.deltaTime;
        hygiene -= hygieneLoss * Time.deltaTime;

        if (energy <= 0) Die("exhaustion");
        else if (fullness <= 0) Die("starvation");
        else if (hygiene <= 0) Die("poor hygiene");
    }

    [ContextMenu("Feed")]
    public void Feed()
    {
        if (!isAlive) return;
        fullness = Mathf.Min(fullness + 40f, 100f);
        energy = Mathf.Min(energy + 10f, 100f);
    }

    [ContextMenu("Play")]
    public void Play()
    {
        if (!isAlive) return;
        energy -= 15f;
        fullness -= 5f;
    }

    [ContextMenu("Sleep")]
    public void Sleep()
    {
        if (!isAlive) return;
        energy = Mathf.Min(energy + 30f, 100f);
    }

    [ContextMenu("Bathe")]
    public void Bathe()
    {
        if (!isAlive) return;
        hygiene = 100f;
        energy -= 10f;
    }

    void Die(string cause)
    {
        isAlive = false;
        GetComponent<SpriteRenderer>().color = Color.gray;
        Debug.Log(dogName + " died from " + cause);
    }
}